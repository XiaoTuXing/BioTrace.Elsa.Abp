using System.ComponentModel.DataAnnotations;

namespace BioTrace.Elsa.Abp.Borrowing;

public class BorrowRequestApprovalDto
{
    [StringLength(BorrowRequestConsts.MaxApprovalCommentLength)]
    public string? Comment { get; set; }
}
