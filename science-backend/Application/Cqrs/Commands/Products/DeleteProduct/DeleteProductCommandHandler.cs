using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Cqrs.Commands.Products.DeleteProduct;

public class DeleteProductCommandHandler(IGenericRepository genericRepository) : IRequestHandler<DeleteProductCommand, Unit>
{
    public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        Product product = await genericRepository.FirstOrDefaultAsync<Product>(p => p.Id == request.Request.Id) ?? throw new Exception("Product not found");
        genericRepository.Remove(product);
        await genericRepository.Commit();
        return Unit.Value;
    }
}
