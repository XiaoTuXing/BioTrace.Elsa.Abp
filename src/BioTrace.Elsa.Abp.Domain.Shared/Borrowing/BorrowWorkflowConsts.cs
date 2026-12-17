namespace BioTrace.Elsa.Abp.Borrowing;

/// <summary>
/// Identifiers shared by the borrow-request approval workflow definition and the API that drives it.
/// </summary>
public static class BorrowWorkflowConsts
{
    public const string DefinitionId = "borrow-request-approval";

    public const string DefinitionName = "Borrow Request Approval";

    public const string ApprovalSignal = "BorrowApproval";

    public const string LendSignal = "BorrowLend";

    public const string ReturnSignal = "BorrowReturn";

    public const string BorrowRequestIdInput = "BorrowRequestId";

    public const string ReaderNameInput = "ReaderName";

    public const string BookNameInput = "BookName";

    public const string DueDateInput = "DueDate";

    public const string ApprovalCommentInput = "ApprovalComment";

    /// <summary>
    /// Elsa's unique index on (DefinitionId, Version) ignores tenants, so each tenant needs its own definition id.
    /// </summary>
    public static string GetDefinitionId(string? elsaTenantId)
        => string.IsNullOrEmpty(elsaTenantId) ? DefinitionId : $"{DefinitionId}-{elsaTenantId}";
}
