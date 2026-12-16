using Volo.Abp.Application.Dtos;

namespace BioTrace.Elsa.Abp.Borrowing;

public class BorrowRequestListRequestDto : PagedAndSortedResultRequestDto
{
    public Guid? ReaderId { get; set; }

    public Guid? BookId { get; set; }

    public BorrowRequestStatus? Status { get; set; }
}
