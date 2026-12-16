using BioTrace.Elsa.Abp.Localization;
using BioTrace.Elsa.Abp.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace BioTrace.Elsa.Abp.Readers;

[Authorize(LibraryPermissions.Readers.Default)]
public class ReaderAppService
    : CrudAppService<Reader, ReaderDto, Guid, PagedAndSortedResultRequestDto, ReaderCreateUpdateDto>,
      IReaderAppService
{
    public ReaderAppService(IRepository<Reader, Guid> repository)
        : base(repository)
    {
        LocalizationResource = typeof(AbpResource);
        ObjectMapperContext = typeof(AbpApplicationModule);

        GetPolicyName = LibraryPermissions.Readers.Default;
        GetListPolicyName = LibraryPermissions.Readers.Default;
        CreatePolicyName = LibraryPermissions.Readers.Create;
        UpdatePolicyName = LibraryPermissions.Readers.Edit;
        DeletePolicyName = LibraryPermissions.Readers.Delete;
    }

    protected override Reader MapToEntity(ReaderCreateUpdateDto input)
    {
        var reader = new Reader(GuidGenerator.Create(), input.FirstName, input.LastName);
        MapToEntity(input, reader);
        return reader;
    }

    protected override void MapToEntity(ReaderCreateUpdateDto input, Reader entity)
    {
        entity.FirstName = input.FirstName;
        entity.LastName = input.LastName;
        entity.Birthday = input.Birthday;
        entity.PhoneNumber = input.PhoneNumber;
        entity.Email = input.Email;
        entity.StreetAddress = input.StreetAddress;
        entity.City = input.City;
        entity.State = input.State;
        entity.Zip = input.Zip;
    }
}
