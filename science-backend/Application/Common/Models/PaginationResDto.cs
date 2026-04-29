namespace Application.Common.Models;

public class PaginationResDto<T>
{
    public PaginationResDto(List<T> items,int totalCount)
    {
        Items = items;
        TotalCount = totalCount;
    }
    public List<T> Items { get; set; }
    public int TotalCount { get; set; }
}
