using System.ComponentModel.DataAnnotations;

namespace BioTrace.Elsa.Abp.Books;

public class CategoryCreateUpdateDto
{
    [Required]
    [StringLength(CategoryConsts.MaxNameLength)]
    public string Name { get; set; } = default!;
}
