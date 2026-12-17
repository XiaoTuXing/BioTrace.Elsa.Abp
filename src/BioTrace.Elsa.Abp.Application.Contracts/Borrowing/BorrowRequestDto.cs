using Volo.Abp.Application.Dtos;

namespace BioTrace.Elsa.Abp.Borrowing;

public class BorrowRequestDto : EntityDto<Guid>
{
    public Guid ReaderId { get; set; }

    public string ReaderName { get; set; } = default!;

    public Guid BookId { get; set; }

    public string BookName { get; set; } = default!;

    public BorrowRequestStatus Status { get; set; }

    public string? Remark { get; set; }

    public string? ApprovalComment { get; set; }

    public string? WorkflowInstanceId { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime? BorrowedDate { get; set; }

    public DateTime? ReturnedDate { get; set; }

    public DateTime RequestedDate { get; set; }
}
