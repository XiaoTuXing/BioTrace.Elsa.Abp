using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace BioTrace.Elsa.Abp.Books;

public interface ICategoryAppService : ICrudAppService<
    CategoryDto,
    Guid,
    PagedAndSortedResultRequestDto,
    CategoryCreateUpdateDto>
{
}
