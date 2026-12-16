using Volo.Abp.Application.Dtos;

namespace BioTrace.Elsa.Abp.Books;

public class AuthorDto : EntityDto<Guid>
{
    public string Name { get; set; } = default!;
}
