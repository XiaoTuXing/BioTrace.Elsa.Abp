using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace BioTrace.Elsa.Abp.Books;

public interface IBookAppService : ICrudAppService<
    BookDto,
    Guid,
    PagedAndSortedResultRequestDto,
    BookCreateUpdateDto>
{
}
