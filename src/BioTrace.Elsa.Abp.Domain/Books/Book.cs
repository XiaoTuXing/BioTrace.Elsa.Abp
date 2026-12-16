using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace BioTrace.Elsa.Abp.Books;

public class Book : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public string Name { get; set; } = default!;

    public DateTime? PublishDate { get; set; }

    public decimal Price { get; set; }

    public Guid? TenantId { get; protected set; }

    public ICollection<Author> Authors { get; set; } = [];

    public ICollection<Category> Categories { get; set; } = [];

    protected Book()
    {
    }

    public Book(Guid id, string name, DateTime? publishDate, decimal price, Guid? tenantId = null)
        : base(id)
    {
        Name = name;
        PublishDate = publishDate;
        Price = price;
        TenantId = tenantId;
    }
}
