using BioTrace.Elsa.Abp.Books;
using BioTrace.Elsa.Abp.Borrowing;
using BioTrace.Elsa.Abp.Readers;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace BioTrace.Elsa.Abp.EntityFrameworkCore;

public static class AbpDbContextModelCreatingExtensions
{
    public static void ConfigureAbp(
        this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.Entity<Book>(b =>
        {
            b.ToTable(AbpDbProperties.DbTablePrefix + "Books", AbpDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Name).IsRequired().HasMaxLength(BookConsts.MaxNameLength);
            b.Property(x => x.Price).HasPrecision(18, 2);

            b.HasMany(x => x.Authors).WithMany().UsingEntity(j =>
                j.ToTable(AbpDbProperties.DbTablePrefix + "BookAuthors", AbpDbProperties.DbSchema));
            b.HasMany(x => x.Categories).WithMany().UsingEntity(j =>
                j.ToTable(AbpDbProperties.DbTablePrefix + "BookCategories", AbpDbProperties.DbSchema));

            b.HasIndex(x => x.Name);
        });

        builder.Entity<Author>(b =>
        {
            b.ToTable(AbpDbProperties.DbTablePrefix + "Authors", AbpDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Name).IsRequired().HasMaxLength(AuthorConsts.MaxNameLength);

            b.HasIndex(x => x.Name);
        });

        builder.Entity<Category>(b =>
        {
            b.ToTable(AbpDbProperties.DbTablePrefix + "Categories", AbpDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Name).IsRequired().HasMaxLength(CategoryConsts.MaxNameLength);

            b.HasIndex(x => x.Name);
        });

        builder.Entity<Reader>(b =>
        {
            b.ToTable(AbpDbProperties.DbTablePrefix + "Readers", AbpDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.FirstName).IsRequired().HasMaxLength(ReaderConsts.MaxFirstNameLength);
            b.Property(x => x.LastName).IsRequired().HasMaxLength(ReaderConsts.MaxLastNameLength);
            b.Property(x => x.PhoneNumber).HasMaxLength(ReaderConsts.MaxPhoneNumberLength);
            b.Property(x => x.Email).HasMaxLength(ReaderConsts.MaxEmailLength);
            b.Property(x => x.StreetAddress).HasMaxLength(ReaderConsts.MaxStreetAddressLength);
            b.Property(x => x.City).HasMaxLength(ReaderConsts.MaxCityLength);
            b.Property(x => x.State).HasMaxLength(ReaderConsts.MaxStateLength);
            b.Property(x => x.Zip).HasMaxLength(ReaderConsts.MaxZipLength);

            b.HasIndex(x => x.LastName);
        });

        builder.Entity<BorrowRequest>(b =>
        {
            b.ToTable(AbpDbProperties.DbTablePrefix + "BorrowRequests", AbpDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Remark).HasMaxLength(BorrowRequestConsts.MaxRemarkLength);
            b.Property(x => x.ApprovalComment).HasMaxLength(BorrowRequestConsts.MaxApprovalCommentLength);
            b.Property(x => x.WorkflowInstanceId).HasMaxLength(BorrowRequestConsts.MaxWorkflowInstanceIdLength);

            b.HasIndex(x => x.ReaderId);
            b.HasIndex(x => x.BookId);
            b.HasIndex(x => x.Status);
        });
    }
}
