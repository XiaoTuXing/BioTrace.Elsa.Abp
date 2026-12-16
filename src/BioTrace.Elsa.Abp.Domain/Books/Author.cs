using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace BioTrace.Elsa.Abp.Books;

public class Author : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public string Name { get; set; } = default!;

    public Guid? TenantId { get; protected set; }

    protected Author()
    {
    }

    public Author(Guid id, string name, Guid? tenantId = null)
        : base(id)
    {
        Name = name;
        TenantId = tenantId;
    }
}
