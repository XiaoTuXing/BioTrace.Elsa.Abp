using BioTrace.Elsa.Abp.Localization;
using BioTrace.Elsa.Abp.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace BioTrace.Elsa.Abp.Books;

[Authorize(LibraryPermissions.Authors.Default)]
public class AuthorAppService
    : CrudAppService<Author, AuthorDto, Guid, PagedAndSortedResultRequestDto, AuthorCreateUpdateDto>,
      IAuthorAppService
{
    public AuthorAppService(IRepository<Author, Guid> repository)
        : base(repository)
    {
        LocalizationResource = typeof(AbpResource);
        ObjectMapperContext = typeof(AbpApplicationModule);

        GetPolicyName = LibraryPermissions.Authors.Default;
        GetListPolicyName = LibraryPermissions.Authors.Default;
        CreatePolicyName = LibraryPermissions.Authors.Create;
        UpdatePolicyName = LibraryPermissions.Authors.Edit;
        DeletePolicyName = LibraryPermissions.Authors.Delete;
    }

    protected override Author MapToEntity(AuthorCreateUpdateDto input)
    {
        return new Author(GuidGenerator.Create(), input.Name);
    }

    protected override void MapToEntity(AuthorCreateUpdateDto input, Author entity)
    {
        entity.Name = input.Name;
    }
}
