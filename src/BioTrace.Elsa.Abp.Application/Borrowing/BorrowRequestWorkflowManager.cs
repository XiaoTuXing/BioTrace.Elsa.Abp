using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Elsa.Common.Models;
using Elsa.Common.Multitenancy;
using Elsa.Workflows.Management;
using Elsa.Workflows.Management.Filters;
using Elsa.Workflows.Models;
using Elsa.Workflows.Runtime;
using Elsa.Workflows.Runtime.Filters;
using Elsa.Workflows.Runtime.Messages;
using Elsa.Workflows.Runtime.Options;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;

namespace BioTrace.Elsa.Abp.Borrowing;

public class BorrowRequestWorkflowManager : IBorrowRequestWorkflowManager, ITransientDependency
{
    private readonly IWorkflowRuntime _workflowRuntime;
    private readonly IWorkflowResumer _workflowResumer;
    private readonly IBookmarkStore _bookmarkStore;
    private readonly IWorkflowDefinitionStore _workflowDefinitionStore;
    private readonly ITenantAccessor _tenantAccessor;
    private readonly ILogger<BorrowRequestWorkflowManager> _logger;

    public BorrowRequestWorkflowManager(
        IWorkflowRuntime workflowRuntime,
        IWorkflowResumer workflowResumer,
        IBookmarkStore bookmarkStore,
        IWorkflowDefinitionStore workflowDefinitionStore,
        ITenantAccessor tenantAccessor,
        ILogger<BorrowRequestWorkflowManager> logger)
    {
        _workflowRuntime = workflowRuntime;
        _workflowResumer = workflowResumer;
        _bookmarkStore = bookmarkStore;
        _workflowDefinitionStore = workflowDefinitionStore;
        _tenantAccessor = tenantAccessor;
        _logger = logger;
    }

    public virtual async Task<string?> TryStartAsync(
        Guid borrowRequestId,
        string readerName,
        string bookName,
        CancellationToken cancellationToken = default)
    {
        var definitionId = BorrowWorkflowConsts.GetDefinitionId(_tenantAccessor.Tenant?.Id);

        var definition = await _workflowDefinitionStore.FindAsync(
            new WorkflowDefinitionFilter
            {
                DefinitionId = definitionId,
                VersionOptions = VersionOptions.Published
            },
            cancellationToken);

        if (definition == null)
        {
            _logger.LogDebug(
                "Borrow request {BorrowRequestId} runs without a workflow: '{DefinitionId}' has no published version.",
                borrowRequestId,
                definitionId);

            return null;
        }

        var client = await _workflowRuntime.CreateClientAsync(cancellationToken);

        var response = await client.CreateAndRunInstanceAsync(
            new CreateAndRunWorkflowInstanceRequest
            {
                WorkflowDefinitionHandle = WorkflowDefinitionHandle.ByDefinitionId(
                    definitionId,
                    VersionOptions.Published),
                CorrelationId = borrowRequestId.ToString(),
                Name = $"{readerName} - {bookName}",
                Input = new Dictionary<string, object>
                {
                    [BorrowWorkflowConsts.BorrowRequestIdInput] = borrowRequestId.ToString(),
                    [BorrowWorkflowConsts.ReaderNameInput] = readerName,
                    [BorrowWorkflowConsts.BookNameInput] = bookName
                }
            },
            cancellationToken);

        _logger.LogInformation(
            "Started workflow instance {WorkflowInstanceId} for borrow request {BorrowRequestId}.",
            response.WorkflowInstanceId,
            borrowRequestId);

        return response.WorkflowInstanceId;
    }

    public virtual async Task ResumeAsync(
        string workflowInstanceId,
        string signalName,
        IDictionary<string, object> input,
        CancellationToken cancellationToken = default)
    {
        var responses = await _workflowResumer.ResumeAsync(
            new BookmarkFilter
            {
                WorkflowInstanceId = workflowInstanceId,
                Name = signalName
            },
            new ResumeBookmarkOptions
            {
                Input = input
            },
            cancellationToken);

        var resumed = responses.ToList();
        if (resumed.Count == 0)
        {
            _logger.LogWarning(
                "No bookmark '{SignalName}' was waiting on workflow instance {WorkflowInstanceId}.",
                signalName,
                workflowInstanceId);

            return;
        }

        foreach (var response in resumed)
        {
            _logger.LogInformation(
                "Workflow instance {WorkflowInstanceId} resumed on '{SignalName}': {Status}/{SubStatus}.",
                workflowInstanceId,
                signalName,
                response.Status,
                response.SubStatus);
        }
    }

    public virtual async Task CancelAsync(string workflowInstanceId, CancellationToken cancellationToken = default)
    {
        var client = await _workflowRuntime.CreateClientAsync(workflowInstanceId, cancellationToken);

        await client.CancelAsync(cancellationToken);

        // Cancelling does not drop the pending bookmarks, which would leave the instance listed as waiting for input.
        await _bookmarkStore.DeleteAsync(new BookmarkFilter { WorkflowInstanceId = workflowInstanceId }, cancellationToken);

        _logger.LogInformation("Cancelled workflow instance {WorkflowInstanceId}.", workflowInstanceId);
    }
}
