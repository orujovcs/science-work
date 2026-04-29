using System.ComponentModel.DataAnnotations;

namespace Application.Cqrs.Commands.Products.DeleteProduct.Dtos;

public class DeleteProductReqDto
{

    [Required]
    public Guid Id { get; set; }
}
