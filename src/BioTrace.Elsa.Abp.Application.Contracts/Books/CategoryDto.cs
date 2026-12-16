using Volo.Abp.Application.Dtos;

namespace BioTrace.Elsa.Abp.Books;

public class CategoryDto : EntityDto<Guid>
{
    public string Name { get; set; } = default!;
}
