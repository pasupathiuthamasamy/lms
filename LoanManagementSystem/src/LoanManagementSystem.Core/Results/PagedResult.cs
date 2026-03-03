using LoanManagementSystem.Core.Meta;

namespace LoanManagementSystem.Core.Results;

public class PagedResult<T>
{
    public IReadOnlyCollection<T> Items { get; init; }
    public PaginationMeta Meta { get; init; }

    public PagedResult(IReadOnlyCollection<T> items, PaginationMeta meta)
    {
        Items = items;
        Meta = meta;
    }
}
