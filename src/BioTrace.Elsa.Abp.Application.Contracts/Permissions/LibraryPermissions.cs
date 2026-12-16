using Volo.Abp.Reflection;

namespace BioTrace.Elsa.Abp.Permissions;

public static class LibraryPermissions
{
    public const string GroupName = "Library";

    public static class Books
    {
        public const string Default = GroupName + ".Books";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Authors
    {
        public const string Default = GroupName + ".Authors";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Categories
    {
        public const string Default = GroupName + ".Categories";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Readers
    {
        public const string Default = GroupName + ".Readers";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class BorrowRequests
    {
        public const string Default = GroupName + ".BorrowRequests";
        public const string Create = Default + ".Create";
        public const string Approve = Default + ".Approve";
        public const string Lend = Default + ".Lend";
    }

    public static string[] GetAll()
    {
        return ReflectionHelper
            .GetPublicConstantsRecursively(typeof(LibraryPermissions))
            .Where(name => name != GroupName)
            .ToArray();
    }
}
