using System.ComponentModel.DataAnnotations;

namespace BioTrace.Elsa.Abp.Books;

public class BookCreateUpdateDto
{
    [Required]
    [StringLength(BookConsts.MaxNameLength)]
    public string Name { get; set; } = default!;

    public DateTime? PublishDate { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    public Guid[] AuthorIds { get; set; } = [];

    public Guid[] CategoryIds { get; set; } = [];
}
