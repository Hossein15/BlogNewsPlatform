namespace Framework.Application.Contracts;

public sealed record PagedQuery(int PageNumber = 1, int PageSize = 20)
{
    public int GetSkip()
    {
        if (PageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(PageNumber), "Page number must be greater than zero.");

        if (PageSize is < 1 or > 200)
            throw new ArgumentOutOfRangeException(nameof(PageSize), "Page size must be between 1 and 200.");

        return (PageNumber - 1) * PageSize;
    }
}
