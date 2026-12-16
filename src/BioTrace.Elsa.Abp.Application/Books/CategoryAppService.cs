using BioTrace.Elsa.Abp.Localization;
using BioTrace.Elsa.Abp.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace BioTrace.Elsa.Abp.Books;

[Authorize(LibraryPermissions.Categories.Default)]
public class CategoryAppService
    : CrudAppService<Category, CategoryDto, Guid, PagedAndSortedResultRequestDto, CategoryCreateUpdateDto>,
      ICategoryAppService
{
    public CategoryAppService(IRepository<Category, Guid> repository)
        : base(repository)
    {
        LocalizationResource = typeof(AbpResource);
        ObjectMapperContext = typeof(AbpApplicationModule);

        GetPolicyName = LibraryPermissions.Categories.Default;
        GetListPolicyName = LibraryPermissions.Categories.Default;
        CreatePolicyName = LibraryPermissions.Categories.Create;
        UpdatePolicyName = LibraryPermissions.Categories.Edit;
        DeletePolicyName = LibraryPermissions.Categories.Delete;
    }

    protected override Category MapToEntity(CategoryCreateUpdateDto input)
    {
        return new Category(GuidGenerator.Create(), input.Name);
    }

    protected override void MapToEntity(CategoryCreateUpdateDto input, Category entity)
    {
        entity.Name = input.Name;
    }
}
