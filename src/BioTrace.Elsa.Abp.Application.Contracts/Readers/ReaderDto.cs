using Volo.Abp.Application.Dtos;

namespace BioTrace.Elsa.Abp.Readers;

public class ReaderDto : EntityDto<Guid>
{
    public string FirstName { get; set; } = default!;

    public string LastName { get; set; } = default!;

    public DateTime? Birthday { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string? StreetAddress { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Zip { get; set; }
}
