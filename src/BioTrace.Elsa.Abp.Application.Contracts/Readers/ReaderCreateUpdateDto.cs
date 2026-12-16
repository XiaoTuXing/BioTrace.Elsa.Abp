using System.ComponentModel.DataAnnotations;

namespace BioTrace.Elsa.Abp.Readers;

public class ReaderCreateUpdateDto
{
    [Required]
    [StringLength(ReaderConsts.MaxFirstNameLength)]
    public string FirstName { get; set; } = default!;

    [Required]
    [StringLength(ReaderConsts.MaxLastNameLength)]
    public string LastName { get; set; } = default!;

    public DateTime? Birthday { get; set; }

    [StringLength(ReaderConsts.MaxPhoneNumberLength)]
    public string? PhoneNumber { get; set; }

    [StringLength(ReaderConsts.MaxEmailLength)]
    [EmailAddress]
    public string? Email { get; set; }

    [StringLength(ReaderConsts.MaxStreetAddressLength)]
    public string? StreetAddress { get; set; }

    [StringLength(ReaderConsts.MaxCityLength)]
    public string? City { get; set; }

    [StringLength(ReaderConsts.MaxStateLength)]
    public string? State { get; set; }

    [StringLength(ReaderConsts.MaxZipLength)]
    public string? Zip { get; set; }
}
