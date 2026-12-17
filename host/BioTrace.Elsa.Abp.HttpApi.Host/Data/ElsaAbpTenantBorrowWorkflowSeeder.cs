using BioTrace.Elsa.Abp.Borrowing;
using BioTrace.Elsa.Abp.MultiTenancy;
using BioTrace.Elsa.Abp.Workflows;
using Elsa.Common.Models;
using Elsa.Common.Multitenancy;
using Elsa.Workflows;
using Elsa.Workflows.Activities;
using Elsa.Workflows.Management;
using Elsa.Workflows.Management.Filters;
using Elsa.Workflows.Models;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TenantManagement;

namespace BioTrace.Elsa.Abp.Data;

/// <summary>
/// Publishes the borrow-request approval workflow definition for the host and every ABP tenant.
/// </summary>
public class ElsaAbpTenantBorrowWorkflowSeeder : ITransientDependency
{
    private readonly ICurrentTenant _currentTenant;
    private readonly ITenantRepository _tenantRepository;
    private readonly IElsaAbpTenantMapper _tenantMapper;
    private readonly ITenantsProvider _tenantsProvider;
    private readonly ITenantAccessor _tenantAccessor;
    private readonly IWorkflowDefinitionPublisher _workflowDefinitionPublisher;
    private readonly IWorkflowDefinitionStore _workflowDefinitionStore;
    private readonly IActivityRegistryPopulator _activityRegistryPopulator;
    private readonly ILogger<ElsaAbpTenantBorrowWorkflowSeeder> _logger;

    public ElsaAbpTenantBorrowWorkflowSeeder(
        ICurrentTenant currentTenant,
        ITenantRepository tenantRepository,
        IElsaAbpTenantMapper tenantMapper,
        ITenantsProvider tenantsProvider,
        ITenantAccessor tenantAccessor,
        IWorkflowDefinitionPublisher workflowDefinitionPublisher,
        IWorkflowDefinitionStore workflowDefinitionStore,
        IActivityRegistryPopulator activityRegistryPopulator,
        ILogger<ElsaAbpTenantBorrowWorkflowSeeder> logger)
    {
        _currentTenant = currentTenant;
        _tenantRepository = tenantRepository;
        _tenantMapper = tenantMapper;
        _tenantsProvider = tenantsProvider;
        _tenantAccessor = tenantAccessor;
        _workflowDefinitionPublisher = workflowDefinitionPublisher;
        _workflowDefinitionStore = workflowDefinitionStore;
        _activityRegistryPopulator = activityRegistryPopulator;
        _logger = logger;
    }

    public virtual async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        // Publishing materializes the definition, which needs activity descriptors. Elsa populates them in a
        // startup task that only runs once the host starts, so make sure they exist before we publish.
        await _activityRegistryPopulator.EnsureRegistryPopulatedAsync(cancellationToken);

        await SeedForTenantAsync(null, cancellationToken);

        List<Volo.Abp.TenantManagement.Tenant> tenants;
        using (_currentTenant.Change(null))
        {
            tenants = await _tenantRepository.GetListAsync(cancellationToken: cancellationToken);
        }

        foreach (var tenant in tenants)
        {
            await SeedForTenantAsync(tenant.Id, cancellationToken);
        }
    }

    protected virtual async Task SeedForTenantAsync(Guid? abpTenantId, CancellationToken cancellationToken)
    {
        var elsaTenantId = _tenantMapper.ToElsaTenantId(abpTenantId);
        var elsaTenant = await _tenantsProvider.FindAsync(TenantFilter.ById(elsaTenantId), cancellationToken);
        if (elsaTenant == null)
        {
            _logger.LogWarning(
                "Skip borrow workflow seed: Elsa tenant '{ElsaTenantId}' was not found.",
                elsaTenantId);
            return;
        }

        using (_currentTenant.Change(abpTenantId))
        using (_tenantAccessor.PushContext(elsaTenant))
        {
            var definitionId = BorrowWorkflowConsts.GetDefinitionId(elsaTenantId);

            var published = await _workflowDefinitionStore.FindAsync(
                new WorkflowDefinitionFilter
                {
                    DefinitionId = definitionId,
                    VersionOptions = VersionOptions.Published
                },
                cancellationToken);

            if (published != null)
            {
                return;
            }

            var draft = await _workflowDefinitionStore.FindAsync(
                            new WorkflowDefinitionFilter
                            {
                                DefinitionId = definitionId,
                                VersionOptions = VersionOptions.Latest
                            },
                            cancellationToken)
                        ?? await _workflowDefinitionPublisher.NewAsync(BuildApprovalWorkflow(definitionId), cancellationToken);

            draft.DefinitionId = definitionId;
            draft.Name = BorrowWorkflowConsts.DefinitionName;
            draft.Description = "Waits for the librarian's approval, then tracks lending, return and overdue reminders.";

            await _workflowDefinitionPublisher.SaveDraftAsync(draft, cancellationToken);

            var result = await _workflowDefinitionPublisher.PublishAsync(draft, cancellationToken);
            if (!result.Succeeded)
            {
                _logger.LogError(
                    "Failed to publish '{DefinitionId}' for tenant '{ElsaTenantId}': {Errors}",
                    definitionId,
                    elsaTenantId,
                    string.Join("; ", result.ValidationErrors.Select(x => x.Message)));
                return;
            }

            _logger.LogInformation(
                "Published workflow '{DefinitionId}' version {Version} for tenant '{ElsaTenantId}'.",
                definitionId,
                draft.Version,
                elsaTenantId);
        }
    }

    /// <summary>
    /// Builds the approval flow: approval bookmark, lending bookmark, then either an overdue reminder or the return bookmark.
    /// </summary>
    protected virtual IActivity BuildApprovalWorkflow(string definitionId)
    {
        return new Sequence
        {
            Id = definitionId,
            Name = BorrowWorkflowConsts.DefinitionName,
            Activities =
            {
                new WaitForBorrowSignalActivity
                {
                    Id = "wait-for-approval",
                    Name = "Wait for approval decision",
                    SignalName = new Input<string>(BorrowWorkflowConsts.ApprovalSignal)
                },
                new WaitForBorrowSignalActivity
                {
                    Id = "wait-for-lending",
                    Name = "Wait for the book to be handed over",
                    SignalName = new Input<string>(BorrowWorkflowConsts.LendSignal)
                },
                new Fork
                {
                    Id = "track-return-or-overdue",
                    Name = "Track return or overdue",
                    JoinMode = ForkJoinMode.WaitAny,
                    Branches =
                    {
                        new BorrowOverdueReminderActivity
                        {
                            Id = "overdue-reminder",
                            Name = "Remind when the due date passes",
                            GraceDays = new Input<int>(0)
                        },
                        new WaitForBorrowSignalActivity
                        {
                            Id = "wait-for-return",
                            Name = "Wait for the book to be returned",
                            SignalName = new Input<string>(BorrowWorkflowConsts.ReturnSignal)
                        }
                    }
                }
            }
        };
    }
}
