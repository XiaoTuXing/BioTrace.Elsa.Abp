using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace BioTrace.Elsa.Abp.Borrowing;

public class BorrowRequest : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid ReaderId { get; protected set; }

    public Guid BookId { get; protected set; }

    public BorrowRequestStatus Status { get; protected set; }

    public string? Remark { get; protected set; }

    public string? ApprovalComment { get; protected set; }

    public string? WorkflowInstanceId { get; protected set; }

    public DateTime? DueDate { get; protected set; }

    public DateTime? BorrowedDate { get; protected set; }

    public DateTime? ReturnedDate { get; protected set; }

    public Guid? TenantId { get; protected set; }

    protected BorrowRequest()
    {
    }

    public BorrowRequest(Guid id, Guid readerId, Guid bookId, string? remark = null, Guid? tenantId = null)
        : base(id)
    {
        ReaderId = readerId;
        BookId = bookId;
        Remark = remark;
        TenantId = tenantId;
        Status = BorrowRequestStatus.Submitted;
    }

    public void StartApproval(string workflowInstanceId)
    {
        EnsureStatus(BorrowRequestStatus.Submitted);
        WorkflowInstanceId = workflowInstanceId;
        Status = BorrowRequestStatus.PendingApproval;
    }

    public void Approve(string? comment)
    {
        EnsureStatus(BorrowRequestStatus.Submitted, BorrowRequestStatus.PendingApproval);
        ApprovalComment = comment;
        Status = BorrowRequestStatus.Approved;
    }

    public void Reject(string? comment)
    {
        EnsureStatus(BorrowRequestStatus.Submitted, BorrowRequestStatus.PendingApproval);
        ApprovalComment = comment;
        Status = BorrowRequestStatus.Rejected;
    }

    public void Lend(DateTime dueDate, DateTime borrowedDate)
    {
        EnsureStatus(BorrowRequestStatus.Approved);
        DueDate = dueDate;
        BorrowedDate = borrowedDate;
        Status = BorrowRequestStatus.Borrowed;
    }

    public void Return(DateTime returnedDate)
    {
        EnsureStatus(BorrowRequestStatus.Borrowed);
        ReturnedDate = returnedDate;
        Status = BorrowRequestStatus.Returned;
    }

    public void Cancel()
    {
        EnsureStatus(BorrowRequestStatus.Submitted, BorrowRequestStatus.PendingApproval);
        Status = BorrowRequestStatus.Cancelled;
    }

    private void EnsureStatus(params BorrowRequestStatus[] allowed)
    {
        if (Array.IndexOf(allowed, Status) < 0)
        {
            throw new BusinessException(AbpErrorCodes.BorrowRequestInvalidTransition)
                .WithData("CurrentStatus", Status.ToString())
                .WithData("ExpectedStatus", string.Join(" / ", Array.ConvertAll(allowed, x => x.ToString())));
        }
    }
}
