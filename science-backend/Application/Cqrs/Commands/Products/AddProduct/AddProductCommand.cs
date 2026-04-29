using Application.Cqrs.Commands.Products.AddProduct.Dtos;
using MediatR;

namespace Application.Cqrs.Commands.Products.AddProduct;

public class AddProductCommand : IRequest<Unit>
{
    public AddProductReqDto Request { get; set; }
}