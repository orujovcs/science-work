using Application.Cqrs.Commands.Products.DeleteProduct.Dtos;
using MediatR;

namespace Application.Cqrs.Commands.Products.DeleteProduct;

public class DeleteProductCommand : IRequest<Unit>
{
    public DeleteProductReqDto Request { get; set; }
}