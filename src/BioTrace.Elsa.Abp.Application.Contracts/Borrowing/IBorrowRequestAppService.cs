using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace BioTrace.Elsa.Abp.Borrowing;

public interface IBorrowRequestAppService : IApplicationService
{
    Task<BorrowRequestDto> GetAsync(Guid id);

    Task<PagedResultDto<BorrowRequestDto>> GetListAsync(BorrowRequestListRequestDto input);

    Task<BorrowRequestDto> CreateAsync(CreateBorrowRequestDto input);

    Task<BorrowRequestDto> ApproveAsync(Guid id, BorrowRequestApprovalDto input);

    Task<BorrowRequestDto> RejectAsync(Guid id, BorrowRequestApprovalDto input);

    Task<BorrowRequestDto> LendAsync(Guid id, LendBorrowRequestDto input);

    Task<BorrowRequestDto> ReturnAsync(Guid id);

    Task CancelAsync(Guid id);
}
