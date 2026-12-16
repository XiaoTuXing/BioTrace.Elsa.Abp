using BioTrace.Elsa.Abp.Localization;
using BioTrace.Elsa.Abp.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;

namespace BioTrace.Elsa.Abp.Books;

[Authorize(LibraryPermissions.Books.Default)]
public class BookAppService
    : CrudAppService<Book, BookDto, Guid, PagedAndSortedResultRequestDto, BookCreateUpdateDto>,
      IBookAppService
{
    private readonly IRepository<Author, Guid> _authorRepository;
    private readonly IRepository<Category, Guid> _categoryRepository;

    public BookAppService(
        IRepository<Book, Guid> repository,
        IRepository<Author, Guid> authorRepository,
        IRepository<Category, Guid> categoryRepository)
        : base(repository)
    {
        _authorRepository = authorRepository;
        _categoryRepository = categoryRepository;

        LocalizationResource = typeof(AbpResource);
        ObjectMapperContext = typeof(AbpApplicationModule);

        GetPolicyName = LibraryPermissions.Books.Default;
        GetListPolicyName = LibraryPermissions.Books.Default;
        CreatePolicyName = LibraryPermissions.Books.Create;
        UpdatePolicyName = LibraryPermissions.Books.Edit;
        DeletePolicyName = LibraryPermissions.Books.Delete;
    }

    public override async Task<BookDto> GetAsync(Guid id)
    {
        var entity = await GetEntityByIdAsync(id);
        return ObjectMapper.Map<Book, BookDto>(entity);
    }

    public override async Task<BookDto> CreateAsync(BookCreateUpdateDto input)
    {
        await CheckCreatePolicyAsync();

        var entity = MapToEntity(input);
        TryToSetTenantId(entity);
        await SetRelationsAsync(entity, input);

        await Repository.InsertAsync(entity, autoSave: true);

        return ObjectMapper.Map<Book, BookDto>(entity);
    }

    public override async Task<BookDto> UpdateAsync(Guid id, BookCreateUpdateDto input)
    {
        await CheckUpdatePolicyAsync();

        var entity = await GetEntityByIdAsync(id);
        MapToEntity(input, entity);
        await SetRelationsAsync(entity, input);

        await Repository.UpdateAsync(entity, autoSave: true);

        return ObjectMapper.Map<Book, BookDto>(entity);
    }

    protected override async Task<IQueryable<Book>> CreateFilteredQueryAsync(
        PagedAndSortedResultRequestDto input)
    {
        return await Repository.WithDetailsAsync(x => x.Authors, x => x.Categories);
    }

    protected override async Task<Book> GetEntityByIdAsync(Guid id)
    {
        var query = await Repository.WithDetailsAsync(x => x.Authors, x => x.Categories);
        var entity = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.Id == id));

        return entity ?? throw new EntityNotFoundException(typeof(Book), id);
    }

    protected override Book MapToEntity(BookCreateUpdateDto input)
    {
        var book = new Book(GuidGenerator.Create(), input.Name, input.PublishDate, input.Price);
        book.Authors = [];
        book.Categories = [];
        return book;
    }

    protected override void MapToEntity(BookCreateUpdateDto input, Book entity)
    {
        entity.Name = input.Name;
        entity.PublishDate = input.PublishDate;
        entity.Price = input.Price;
    }

    private async Task SetRelationsAsync(Book book, BookCreateUpdateDto input)
    {
        book.Authors = input.AuthorIds.Length == 0
            ? []
            : await _authorRepository.GetListAsync(x => input.AuthorIds.Contains(x.Id));

        book.Categories = input.CategoryIds.Length == 0
            ? []
            : await _categoryRepository.GetListAsync(x => input.CategoryIds.Contains(x.Id));
    }
}
