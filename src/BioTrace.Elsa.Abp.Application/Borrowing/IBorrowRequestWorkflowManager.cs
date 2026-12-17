using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BioTrace.Elsa.Abp.Borrowing;

/// <summary>
/// Drives the Elsa approval workflow instance that belongs to a <see cref="BorrowRequest" />.
/// </summary>
public interface IBorrowRequestWorkflowManager
{
    /// <summary>
    /// Starts the approval workflow. Returns the workflow instance id, or <c>null</c> when no published definition exists.
    /// </summary>
    Task<string?> TryStartAsync(
        Guid borrowRequestId,
        string readerName,
        string bookName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Resumes the workflow instance waiting on the given bookmark signal.
    /// </summary>
    Task ResumeAsync(
        string workflowInstanceId,
        string signalName,
        IDictionary<string, object> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancels a running workflow instance.
    /// </summary>
    Task CancelAsync(string workflowInstanceId, CancellationToken cancellationToken = default);
}
