using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Cqrs.Commands.Products.AddProduct;

public class AddProductCommandHandler(IGenericRepository genericRepository) : IRequestHandler<AddProductCommand, Unit>
{
    public async Task<Unit> Handle(AddProductCommand request, CancellationToken cancellationToken)
    {
        Product product = Product.Create(request.Request.Name, request.Request.Description, request.Request.Price);
        await genericRepository.AddAsync(product);
        await genericRepository.Commit();
        return Unit.Value;
    }
}
