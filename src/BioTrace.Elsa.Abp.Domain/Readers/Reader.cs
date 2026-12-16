using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace BioTrace.Elsa.Abp.Readers;

public class Reader : FullAuditedAggregateRoot<Guid>, IMultiTenant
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

    public Guid? TenantId { get; protected set; }

    protected Reader()
    {
    }

    public Reader(Guid id, string firstName, string lastName, Guid? tenantId = null)
        : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        TenantId = tenantId;
    }
}
