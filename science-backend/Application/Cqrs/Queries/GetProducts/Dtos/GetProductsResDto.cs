namespace Application.Cqrs.Queries.GetProducts.Dtos;

public class GetProductsResDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Price { get; set; }
}
