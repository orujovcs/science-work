using System.ComponentModel.DataAnnotations;

namespace Application.Cqrs.Commands.Products.UpdateProduct.Dtos;

public class UpdateProductReqDto
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public string Description { get; set; }
    [Required]
    public int Price { get; set; }
}
