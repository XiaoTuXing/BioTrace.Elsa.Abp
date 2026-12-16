using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace BioTrace.Elsa.Abp.Books;

public interface IAuthorAppService : ICrudAppService<
    AuthorDto,
    Guid,
    PagedAndSortedResultRequestDto,
    AuthorCreateUpdateDto>
{
}
