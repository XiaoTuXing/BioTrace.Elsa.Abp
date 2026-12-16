using BioTrace.Elsa.Abp.Books;
using BioTrace.Elsa.Abp.Borrowing;
using BioTrace.Elsa.Abp.Readers;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace BioTrace.Elsa.Abp.EntityFrameworkCore;

[ConnectionStringName(AbpDbProperties.ConnectionStringName)]
public interface IAbpDbContext : IEfCoreDbContext
{
    DbSet<Book> Books { get; }

    DbSet<Author> Authors { get; }

    DbSet<Category> Categories { get; }

    DbSet<Reader> Readers { get; }

    DbSet<BorrowRequest> BorrowRequests { get; }
}
