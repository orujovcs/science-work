using Application.Cqrs.Commands.Products.UpdateProduct.Dtos;
using MediatR;

namespace Application.Cqrs.Commands.Products.UpdateProduct;

public class UpdateProductCommand : IRequest<Unit>
{
    public UpdateProductReqDto Request { get; set; }
}