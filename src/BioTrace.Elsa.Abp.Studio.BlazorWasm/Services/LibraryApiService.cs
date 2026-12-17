using System.Net.Http.Headers;
using System.Net.Http.Json;
using BioTrace.Elsa.Abp.Books;
using BioTrace.Elsa.Abp.Borrowing;
using BioTrace.Elsa.Abp.Readers;
using BioTrace.Elsa.Abp.Studio.Models;
using Elsa.Studio.Authentication.OpenIdConnect.Contracts;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace BioTrace.Elsa.Abp.Studio.Services;

public class LibraryApiService : ILibraryApiService
{
    private const string BooksPath = "api/app/book";
    private const string AuthorsPath = "api/app/author";
    private const string CategoriesPath = "api/app/category";
    private const string ReadersPath = "api/app/reader";
    private const string BorrowRequestsPath = "api/app/borrow-request";

    private readonly HttpClient _httpClient;
    private readonly ITokenProvider _tokenProvider;

    public LibraryApiService(HttpClient httpClient, ITokenProvider tokenProvider)
    {
        _httpClient = httpClient;
        _tokenProvider = tokenProvider;
    }

    public Task<PagedResult<BookDto>> GetBooksAsync(int skipCount, int maxResultCount, CancellationToken cancellationToken = default)
        => GetPagedAsync<BookDto>(BooksPath, skipCount, maxResultCount, cancellationToken);

    public Task<BookDto> CreateBookAsync(BookCreateUpdateDto input, CancellationToken cancellationToken = default)
        => SendAsync<BookCreateUpdateDto, BookDto>(HttpMethod.Post, BooksPath, input, cancellationToken);

    public Task<BookDto> UpdateBookAsync(Guid id, BookCreateUpdateDto input, CancellationToken cancellationToken = default)
        => SendAsync<BookCreateUpdateDto, BookDto>(HttpMethod.Put, $"{BooksPath}/{id:D}", input, cancellationToken);

    public Task DeleteBookAsync(Guid id, CancellationToken cancellationToken = default)
        => DeleteAsync(BooksPath, id, cancellationToken);

    public Task<PagedResult<AuthorDto>> GetAuthorsAsync(int skipCount, int maxResultCount, CancellationToken cancellationToken = default)
        => GetPagedAsync<AuthorDto>(AuthorsPath, skipCount, maxResultCount, cancellationToken);

    public Task<AuthorDto> CreateAuthorAsync(AuthorCreateUpdateDto input, CancellationToken cancellationToken = default)
        => SendAsync<AuthorCreateUpdateDto, AuthorDto>(HttpMethod.Post, AuthorsPath, input, cancellationToken);

    public Task<AuthorDto> UpdateAuthorAsync(Guid id, AuthorCreateUpdateDto input, CancellationToken cancellationToken = default)
        => SendAsync<AuthorCreateUpdateDto, AuthorDto>(HttpMethod.Put, $"{AuthorsPath}/{id:D}", input, cancellationToken);

    public Task DeleteAuthorAsync(Guid id, CancellationToken cancellationToken = default)
        => DeleteAsync(AuthorsPath, id, cancellationToken);

    public Task<PagedResult<CategoryDto>> GetCategoriesAsync(int skipCount, int maxResultCount, CancellationToken cancellationToken = default)
        => GetPagedAsync<CategoryDto>(CategoriesPath, skipCount, maxResultCount, cancellationToken);

    public Task<CategoryDto> CreateCategoryAsync(CategoryCreateUpdateDto input, CancellationToken cancellationToken = default)
        => SendAsync<CategoryCreateUpdateDto, CategoryDto>(HttpMethod.Post, CategoriesPath, input, cancellationToken);

    public Task<CategoryDto> UpdateCategoryAsync(Guid id, CategoryCreateUpdateDto input, CancellationToken cancellationToken = default)
        => SendAsync<CategoryCreateUpdateDto, CategoryDto>(HttpMethod.Put, $"{CategoriesPath}/{id:D}", input, cancellationToken);

    public Task DeleteCategoryAsync(Guid id, CancellationToken cancellationToken = default)
        => DeleteAsync(CategoriesPath, id, cancellationToken);

    public Task<PagedResult<ReaderDto>> GetReadersAsync(int skipCount, int maxResultCount, CancellationToken cancellationToken = default)
        => GetPagedAsync<ReaderDto>(ReadersPath, skipCount, maxResultCount, cancellationToken);

    public Task<ReaderDto> CreateReaderAsync(ReaderCreateUpdateDto input, CancellationToken cancellationToken = default)
        => SendAsync<ReaderCreateUpdateDto, ReaderDto>(HttpMethod.Post, ReadersPath, input, cancellationToken);

    public Task<ReaderDto> UpdateReaderAsync(Guid id, ReaderCreateUpdateDto input, CancellationToken cancellationToken = default)
        => SendAsync<ReaderCreateUpdateDto, ReaderDto>(HttpMethod.Put, $"{ReadersPath}/{id:D}", input, cancellationToken);

    public Task DeleteReaderAsync(Guid id, CancellationToken cancellationToken = default)
        => DeleteAsync(ReadersPath, id, cancellationToken);

    public async Task<PagedResult<BorrowRequestDto>> GetBorrowRequestsAsync(
        int skipCount,
        int maxResultCount,
        BorrowRequestStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = $"?SkipCount={skipCount}&MaxResultCount={maxResultCount}";
        if (status.HasValue)
        {
            query += $"&Status={(int)status.Value}";
        }

        return await GetPagedAsync<BorrowRequestDto>($"{BorrowRequestsPath}{query}", cancellationToken);
    }

    public Task<BorrowRequestDto> CreateBorrowRequestAsync(CreateBorrowRequestDto input, CancellationToken cancellationToken = default)
        => SendAsync<CreateBorrowRequestDto, BorrowRequestDto>(HttpMethod.Post, BorrowRequestsPath, input, cancellationToken);

    public Task<BorrowRequestDto> ApproveBorrowRequestAsync(Guid id, string? comment, CancellationToken cancellationToken = default)
        => SendAsync<BorrowRequestApprovalDto, BorrowRequestDto>(
            HttpMethod.Post,
            $"{BorrowRequestsPath}/{id:D}/approve",
            new BorrowRequestApprovalDto { Comment = comment },
            cancellationToken);

    public Task<BorrowRequestDto> RejectBorrowRequestAsync(Guid id, string? comment, CancellationToken cancellationToken = default)
        => SendAsync<BorrowRequestApprovalDto, BorrowRequestDto>(
            HttpMethod.Post,
            $"{BorrowRequestsPath}/{id:D}/reject",
            new BorrowRequestApprovalDto { Comment = comment },
            cancellationToken);

    public Task<BorrowRequestDto> LendBorrowRequestAsync(Guid id, DateTime dueDate, CancellationToken cancellationToken = default)
        => SendAsync<LendBorrowRequestDto, BorrowRequestDto>(
            HttpMethod.Post,
            $"{BorrowRequestsPath}/{id:D}/lend",
            new LendBorrowRequestDto { DueDate = dueDate },
            cancellationToken);

    public Task<BorrowRequestDto> ReturnBorrowRequestAsync(Guid id, CancellationToken cancellationToken = default)
        => SendAsync<BorrowRequestDto>(HttpMethod.Post, $"{BorrowRequestsPath}/{id:D}/return", cancellationToken);

    public Task CancelBorrowRequestAsync(Guid id, CancellationToken cancellationToken = default)
        => SendAsync(HttpMethod.Post, $"{BorrowRequestsPath}/{id:D}/cancel", cancellationToken);

    private async Task<PagedResult<T>> GetPagedAsync<T>(
        string path,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken)
        => await GetPagedAsync<T>($"{path}?SkipCount={skipCount}&MaxResultCount={maxResultCount}", cancellationToken);

    private async Task<PagedResult<T>> GetPagedAsync<T>(string pathWithQuery, CancellationToken cancellationToken)
    {
        using var request = await CreateRequestAsync(HttpMethod.Get, pathWithQuery, cancellationToken);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<PagedResult<T>>(cancellationToken)
               ?? new PagedResult<T>();
    }

    private async Task<TResult> SendAsync<TInput, TResult>(
        HttpMethod method,
        string path,
        TInput input,
        CancellationToken cancellationToken)
    {
        using var request = await CreateRequestAsync(method, path, cancellationToken);
        request.Content = JsonContent.Create(input);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TResult>(cancellationToken)
               ?? throw new InvalidOperationException($"The API did not return a {typeof(TResult).Name} payload.");
    }

    private async Task<TResult> SendAsync<TResult>(HttpMethod method, string path, CancellationToken cancellationToken)
    {
        using var request = await CreateRequestAsync(method, path, cancellationToken);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TResult>(cancellationToken)
               ?? throw new InvalidOperationException($"The API did not return a {typeof(TResult).Name} payload.");
    }

    private async Task SendAsync(HttpMethod method, string path, CancellationToken cancellationToken)
    {
        using var request = await CreateRequestAsync(method, path, cancellationToken);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private async Task DeleteAsync(string path, Guid id, CancellationToken cancellationToken)
    {
        using var request = await CreateRequestAsync(HttpMethod.Delete, $"{path}/{id:D}", cancellationToken);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private async Task<HttpRequestMessage> CreateRequestAsync(
        HttpMethod method,
        string uri,
        CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(method, uri);

        // The ABP identity cookie triggers antiforgery validation on unsafe verbs (HTTP 400); bearer-only avoids it.
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Omit);

        var token = await _tokenProvider.GetAccessTokenAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return request;
    }
}
