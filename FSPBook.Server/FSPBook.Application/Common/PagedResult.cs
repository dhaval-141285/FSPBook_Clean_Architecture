namespace FSPBook.Application.Common;

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => TotalCount == 0 ? 1 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
    public int FirstItemNumber => TotalCount == 0 || Items.Count == 0 ? 0 : ((Page - 1) * PageSize) + 1;
    public int LastItemNumber => FirstItemNumber == 0 ? 0 : FirstItemNumber + Items.Count - 1;
}
