using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace BioTrace.Elsa.Abp.Readers;

public interface IReaderAppService : ICrudAppService<
    ReaderDto,
    Guid,
    PagedAndSortedResultRequestDto,
    ReaderCreateUpdateDto>
{
}
