using System.ComponentModel.DataAnnotations;

namespace Application.Cqrs.Commands.Products.AddProduct.Dtos;

public class AddProductReqDto
{
    [Required]
    public string Name { get; set; }
    [Required]
    public string Description { get; set; }
    [Required]
    public int Price { get; set; }
}
