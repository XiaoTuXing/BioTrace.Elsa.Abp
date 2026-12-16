using BioTrace.Elsa.Abp.Books;
using BioTrace.Elsa.Abp.Borrowing;
using BioTrace.Elsa.Abp.Readers;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace BioTrace.Elsa.Abp.EntityFrameworkCore;

[ConnectionStringName(AbpDbProperties.ConnectionStringName)]
public class AbpDbContext : AbpDbContext<AbpDbContext>, IAbpDbContext
{
    public DbSet<Book> Books { get; set; }

    public DbSet<Author> Authors { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Reader> Readers { get; set; }

    public DbSet<BorrowRequest> BorrowRequests { get; set; }

    public AbpDbContext(DbContextOptions<AbpDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ConfigureAbp();
    }
}
