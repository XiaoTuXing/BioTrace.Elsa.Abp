using BioTrace.Elsa.Abp.Books;
using BioTrace.Elsa.Abp.Localization;
using BioTrace.Elsa.Abp.Permissions;
using BioTrace.Elsa.Abp.Readers;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Timing;
using Volo.Abp.Threading;

namespace BioTrace.Elsa.Abp.Borrowing;

[Authorize(LibraryPermissions.BorrowRequests.Default)]
public class BorrowRequestAppService : ApplicationService, IBorrowRequestAppService
{
    private readonly IRepository<BorrowRequest, Guid> _repository;
    private readonly IRepository<Reader, Guid> _readerRepository;
    private readonly IRepository<Book, Guid> _bookRepository;
    private readonly IBorrowRequestWorkflowManager _workflowManager;
    private readonly IClock _clock;

    protected ICancellationTokenProvider CancellationTokenProvider { get; }

    public BorrowRequestAppService(
        IRepository<BorrowRequest, Guid> repository,
        IRepository<Reader, Guid> readerRepository,
        IRepository<Book, Guid> bookRepository,
        IBorrowRequestWorkflowManager workflowManager,
        IClock clock,
        ICancellationTokenProvider cancellationTokenProvider)
    {
        _repository = repository;
        _readerRepository = readerRepository;
        _bookRepository = bookRepository;
        _workflowManager = workflowManager;
        _clock = clock;
        CancellationTokenProvider = cancellationTokenProvider;

        LocalizationResource = typeof(AbpResource);
    }

    public virtual async Task<BorrowRequestDto> GetAsync(Guid id)
    {
        var entity = await _repository.GetAsync(id);
        var names = await ResolveNamesAsync([entity]);

        return ToDto(entity, names);
    }

    public virtual async Task<PagedResultDto<BorrowRequestDto>> GetListAsync(BorrowRequestListRequestDto input)
    {
        var query = await _repository.GetQueryableAsync();

        query = query
            .WhereIf(input.ReaderId.HasValue, x => x.ReaderId == input.ReaderId!.Value)
            .WhereIf(input.BookId.HasValue, x => x.BookId == input.BookId!.Value)
            .WhereIf(input.Status.HasValue, x => x.Status == input.Status!.Value);

        var totalCount = await AsyncExecuter.CountAsync(query);

        var items = await AsyncExecuter.ToListAsync(
            query.OrderByDescending(x => x.CreationTime).Skip(input.SkipCount).Take(input.MaxResultCount));

        var names = await ResolveNamesAsync(items);

        return new PagedResultDto<BorrowRequestDto>(
            totalCount,
            items.Select(x => ToDto(x, names)).ToList());
    }

    [Authorize(LibraryPermissions.BorrowRequests.Create)]
    public virtual async Task<BorrowRequestDto> CreateAsync(CreateBorrowRequestDto input)
    {
        if (await _readerRepository.FindAsync(input.ReaderId) is null)
        {
            throw new EntityNotFoundException(typeof(Reader), input.ReaderId);
        }

        if (await _bookRepository.FindAsync(input.BookId) is null)
        {
            throw new EntityNotFoundException(typeof(Book), input.BookId);
        }

        var entity = new BorrowRequest(
            GuidGenerator.Create(),
            input.ReaderId,
            input.BookId,
            input.Remark,
            CurrentTenant.Id);

        await _repository.InsertAsync(entity, autoSave: true);

        var names = await ResolveNamesAsync([entity]);

        var workflowInstanceId = await _workflowManager.TryStartAsync(
            entity.Id,
            names.TryGetValue(entity.ReaderId, out var readerName) ? readerName : entity.ReaderId.ToString(),
            names.TryGetValue(entity.BookId, out var bookName) ? bookName : entity.BookId.ToString(),
            CancellationTokenProvider.Token);

        if (workflowInstanceId != null)
        {
            entity.StartApproval(workflowInstanceId);

            await _repository.UpdateAsync(entity, autoSave: true);
        }

        return ToDto(entity, names);
    }

    [Authorize(LibraryPermissions.BorrowRequests.Approve)]
    public virtual Task<BorrowRequestDto> ApproveAsync(Guid id, BorrowRequestApprovalDto input)
        => TransitionAsync(
            id,
            x => x.Approve(input.Comment),
            x => ResumeAsync(x, BorrowWorkflowConsts.ApprovalSignal, new Dictionary<string, object>
            {
                [BorrowWorkflowConsts.ApprovalCommentInput] = input.Comment ?? string.Empty
            }));

    [Authorize(LibraryPermissions.BorrowRequests.Approve)]
    public virtual Task<BorrowRequestDto> RejectAsync(Guid id, BorrowRequestApprovalDto input)
        => TransitionAsync(
            id,
            x => x.Reject(input.Comment),
            x => CancelWorkflowAsync(x));

    [Authorize(LibraryPermissions.BorrowRequests.Lend)]
    public virtual async Task<BorrowRequestDto> LendAsync(Guid id, LendBorrowRequestDto input)
    {
        if (input.DueDate <= _clock.Now)
        {
            throw new UserFriendlyException(L["BorrowRequestDueDateMustBeFuture"]!);
        }

        return await TransitionAsync(
            id,
            x => x.Lend(input.DueDate, _clock.Now),
            x => ResumeAsync(x, BorrowWorkflowConsts.LendSignal, new Dictionary<string, object>
            {
                [BorrowWorkflowConsts.DueDateInput] = input.DueDate
            }));
    }

    [Authorize(LibraryPermissions.BorrowRequests.Lend)]
    public virtual Task<BorrowRequestDto> ReturnAsync(Guid id)
        => TransitionAsync(
            id,
            x => x.Return(_clock.Now),
            x => ResumeAsync(x, BorrowWorkflowConsts.ReturnSignal, new Dictionary<string, object>()));

    [Authorize(LibraryPermissions.BorrowRequests.Create)]
    public virtual async Task CancelAsync(Guid id)
    {
        await TransitionAsync(id, x => x.Cancel(), CancelWorkflowAsync);
    }

    private async Task<BorrowRequestDto> TransitionAsync(
        Guid id,
        Action<BorrowRequest> transition,
        Func<BorrowRequest, Task>? workflowAction = null)
    {
        var entity = await _repository.GetAsync(id);

        if (workflowAction != null)
        {
            await workflowAction(entity);
        }

        transition(entity);

        await _repository.UpdateAsync(entity, autoSave: true);

        var names = await ResolveNamesAsync([entity]);

        return ToDto(entity, names);
    }

    private Task ResumeAsync(BorrowRequest entity, string signalName, IDictionary<string, object> input)
    {
        return entity.WorkflowInstanceId == null
            ? Task.CompletedTask
            : _workflowManager.ResumeAsync(entity.WorkflowInstanceId, signalName, input, CancellationTokenProvider.Token);
    }

    private Task CancelWorkflowAsync(BorrowRequest entity)
    {
        return entity.WorkflowInstanceId == null
            ? Task.CompletedTask
            : _workflowManager.CancelAsync(entity.WorkflowInstanceId, CancellationTokenProvider.Token);
    }

    private async Task<Dictionary<Guid, string>> ResolveNamesAsync(IReadOnlyCollection<BorrowRequest> requests)
    {
        var readerIds = requests.Select(x => x.ReaderId).Distinct().ToArray();
        var bookIds = requests.Select(x => x.BookId).Distinct().ToArray();

        var names = new Dictionary<Guid, string>();

        if (readerIds.Length > 0)
        {
            foreach (var reader in await _readerRepository.GetListAsync(x => readerIds.Contains(x.Id)))
            {
                names[reader.Id] = $"{reader.FirstName} {reader.LastName}";
            }
        }

        if (bookIds.Length > 0)
        {
            foreach (var book in await _bookRepository.GetListAsync(x => bookIds.Contains(x.Id)))
            {
                names[book.Id] = book.Name;
            }
        }

        return names;
    }

    private static BorrowRequestDto ToDto(BorrowRequest entity, IReadOnlyDictionary<Guid, string> names)
    {
        return new BorrowRequestDto
        {
            Id = entity.Id,
            ReaderId = entity.ReaderId,
            ReaderName = names.TryGetValue(entity.ReaderId, out var readerName) ? readerName : string.Empty,
            BookId = entity.BookId,
            BookName = names.TryGetValue(entity.BookId, out var bookName) ? bookName : string.Empty,
            Status = entity.Status,
            Remark = entity.Remark,
            ApprovalComment = entity.ApprovalComment,
            WorkflowInstanceId = entity.WorkflowInstanceId,
            DueDate = entity.DueDate,
            BorrowedDate = entity.BorrowedDate,
            ReturnedDate = entity.ReturnedDate,
            RequestedDate = entity.CreationTime
        };
    }
}
