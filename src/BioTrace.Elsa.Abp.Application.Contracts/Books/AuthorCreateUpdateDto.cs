using System.ComponentModel.DataAnnotations;

namespace BioTrace.Elsa.Abp.Books;

public class AuthorCreateUpdateDto
{
    [Required]
    [StringLength(AuthorConsts.MaxNameLength)]
    public string Name { get; set; } = default!;
}
