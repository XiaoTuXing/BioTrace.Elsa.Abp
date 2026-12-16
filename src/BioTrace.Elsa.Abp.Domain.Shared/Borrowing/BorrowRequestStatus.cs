namespace BioTrace.Elsa.Abp.Borrowing;

public enum BorrowRequestStatus
{
    Submitted = 0,

    PendingApproval = 1,

    Approved = 2,

    Rejected = 3,

    Borrowed = 4,

    Returned = 5,

    Cancelled = 6
}
