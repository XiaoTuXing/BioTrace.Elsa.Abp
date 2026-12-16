using System.ComponentModel.DataAnnotations;

namespace BioTrace.Elsa.Abp.Borrowing;

public class CreateBorrowRequestDto
{
    public Guid ReaderId { get; set; }

    public Guid BookId { get; set; }

    [StringLength(BorrowRequestConsts.MaxRemarkLength)]
    public string? Remark { get; set; }
}
