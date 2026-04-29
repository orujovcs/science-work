namespace Application.Cqrs.Queries.GetProducts.Dtos;

public class GetProductsReqDto
{
    public int PageIndex { get; set; } = 1;
    public int PageCount { get; set; } = 25;
}
