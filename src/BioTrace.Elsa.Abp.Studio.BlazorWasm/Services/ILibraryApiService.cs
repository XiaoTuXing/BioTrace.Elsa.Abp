using BioTrace.Elsa.Abp.Books;
using BioTrace.Elsa.Abp.Readers;
using BioTrace.Elsa.Abp.Studio.Models;

namespace BioTrace.Elsa.Abp.Studio.Services;

public interface ILibraryApiService
{
    Task<PagedResult<BookDto>> GetBooksAsync(int skipCount, int maxResultCount, CancellationToken cancellationToken = default);
    Task<BookDto> CreateBookAsync(BookCreateUpdateDto input, CancellationToken cancellationToken = default);
    Task<BookDto> UpdateBookAsync(Guid id, BookCreateUpdateDto input, CancellationToken cancellationToken = default);
    Task DeleteBookAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResult<AuthorDto>> GetAuthorsAsync(int skipCount, int maxResultCount, CancellationToken cancellationToken = default);
    Task<AuthorDto> CreateAuthorAsync(AuthorCreateUpdateDto input, CancellationToken cancellationToken = default);
    Task<AuthorDto> UpdateAuthorAsync(Guid id, AuthorCreateUpdateDto input, CancellationToken cancellationToken = default);
    Task DeleteAuthorAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResult<CategoryDto>> GetCategoriesAsync(int skipCount, int maxResultCount, CancellationToken cancellationToken = default);
    Task<CategoryDto> CreateCategoryAsync(CategoryCreateUpdateDto input, CancellationToken cancellationToken = default);
    Task<CategoryDto> UpdateCategoryAsync(Guid id, CategoryCreateUpdateDto input, CancellationToken cancellationToken = default);
    Task DeleteCategoryAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResult<ReaderDto>> GetReadersAsync(int skipCount, int maxResultCount, CancellationToken cancellationToken = default);
    Task<ReaderDto> CreateReaderAsync(ReaderCreateUpdateDto input, CancellationToken cancellationToken = default);
    Task<ReaderDto> UpdateReaderAsync(Guid id, ReaderCreateUpdateDto input, CancellationToken cancellationToken = default);
    Task DeleteReaderAsync(Guid id, CancellationToken cancellationToken = default);
}
