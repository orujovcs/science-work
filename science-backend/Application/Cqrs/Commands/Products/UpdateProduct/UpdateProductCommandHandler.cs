using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Cqrs.Commands.Products.UpdateProduct;

public class UpdateProductCommandHandler(IGenericRepository genericRepository) : IRequestHandler<UpdateProductCommand, Unit>
{
    public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        Product product = await genericRepository.FirstOrDefaultAsync<Product>(p => p.Id == request.Request.Id) ?? throw new Exception("Product not found");
        product.Update(
            request.Request.Name,
            request.Request.Description,
            request.Request.Price
        );
        await genericRepository.Commit();
        return Unit.Value;
    }
}
