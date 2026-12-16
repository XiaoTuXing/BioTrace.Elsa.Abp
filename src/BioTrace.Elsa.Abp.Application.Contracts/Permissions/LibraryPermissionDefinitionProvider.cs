using BioTrace.Elsa.Abp.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace BioTrace.Elsa.Abp.Permissions;

public class LibraryPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var libraryGroup = context.AddGroup(LibraryPermissions.GroupName, L("Permission:Library"));

        var books = libraryGroup.AddPermission(
            LibraryPermissions.Books.Default,
            L("Permission:Library.Books"),
            multiTenancySide: MultiTenancySides.Both);
        books.AddChild(
            LibraryPermissions.Books.Create,
            L("Permission:Library.Books.Create"),
            multiTenancySide: MultiTenancySides.Both);
        books.AddChild(
            LibraryPermissions.Books.Edit,
            L("Permission:Library.Books.Edit"),
            multiTenancySide: MultiTenancySides.Both);
        books.AddChild(
            LibraryPermissions.Books.Delete,
            L("Permission:Library.Books.Delete"),
            multiTenancySide: MultiTenancySides.Both);

        var authors = libraryGroup.AddPermission(
            LibraryPermissions.Authors.Default,
            L("Permission:Library.Authors"),
            multiTenancySide: MultiTenancySides.Both);
        authors.AddChild(
            LibraryPermissions.Authors.Create,
            L("Permission:Library.Authors.Create"),
            multiTenancySide: MultiTenancySides.Both);
        authors.AddChild(
            LibraryPermissions.Authors.Edit,
            L("Permission:Library.Authors.Edit"),
            multiTenancySide: MultiTenancySides.Both);
        authors.AddChild(
            LibraryPermissions.Authors.Delete,
            L("Permission:Library.Authors.Delete"),
            multiTenancySide: MultiTenancySides.Both);

        var categories = libraryGroup.AddPermission(
            LibraryPermissions.Categories.Default,
            L("Permission:Library.Categories"),
            multiTenancySide: MultiTenancySides.Both);
        categories.AddChild(
            LibraryPermissions.Categories.Create,
            L("Permission:Library.Categories.Create"),
            multiTenancySide: MultiTenancySides.Both);
        categories.AddChild(
            LibraryPermissions.Categories.Edit,
            L("Permission:Library.Categories.Edit"),
            multiTenancySide: MultiTenancySides.Both);
        categories.AddChild(
            LibraryPermissions.Categories.Delete,
            L("Permission:Library.Categories.Delete"),
            multiTenancySide: MultiTenancySides.Both);

        var readers = libraryGroup.AddPermission(
            LibraryPermissions.Readers.Default,
            L("Permission:Library.Readers"),
            multiTenancySide: MultiTenancySides.Both);
        readers.AddChild(
            LibraryPermissions.Readers.Create,
            L("Permission:Library.Readers.Create"),
            multiTenancySide: MultiTenancySides.Both);
        readers.AddChild(
            LibraryPermissions.Readers.Edit,
            L("Permission:Library.Readers.Edit"),
            multiTenancySide: MultiTenancySides.Both);
        readers.AddChild(
            LibraryPermissions.Readers.Delete,
            L("Permission:Library.Readers.Delete"),
            multiTenancySide: MultiTenancySides.Both);

        var borrowRequests = libraryGroup.AddPermission(
            LibraryPermissions.BorrowRequests.Default,
            L("Permission:Library.BorrowRequests"),
            multiTenancySide: MultiTenancySides.Both);
        borrowRequests.AddChild(
            LibraryPermissions.BorrowRequests.Create,
            L("Permission:Library.BorrowRequests.Create"),
            multiTenancySide: MultiTenancySides.Both);
        borrowRequests.AddChild(
            LibraryPermissions.BorrowRequests.Approve,
            L("Permission:Library.BorrowRequests.Approve"),
            multiTenancySide: MultiTenancySides.Both);
        borrowRequests.AddChild(
            LibraryPermissions.BorrowRequests.Lend,
            L("Permission:Library.BorrowRequests.Lend"),
            multiTenancySide: MultiTenancySides.Both);
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<AbpResource>(name);
    }
}
