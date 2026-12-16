using Volo.Abp.Application.Dtos;

namespace BioTrace.Elsa.Abp.Books;

public class BookDto : EntityDto<Guid>
{
    public string Name { get; set; } = default!;

    public DateTime? PublishDate { get; set; }

    public decimal Price { get; set; }

    public List<AuthorDto> Authors { get; set; } = [];

    public List<CategoryDto> Categories { get; set; } = [];
}
