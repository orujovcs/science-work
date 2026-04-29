using Application.Common.Interfaces.Repositories;
using Application.Common.Models;
using Application.Cqrs.Queries.GetProducts.Dtos;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Cqrs.Queries.GetProducts;

public class GetProductsQueryHandler(IGenericRepository genericRepository) : IRequestHandler<GetProductsQuery, PaginationResDto<GetProductsResDto>>
{
    public async Task<PaginationResDto<GetProductsResDto>> Handle(GetProductsQuery request,CancellationToken cancellationToken)
    {
        var query = genericRepository.GetAsync<Product>();
        int totalCount = await query.CountAsync(cancellationToken);
        List<GetProductsResDto> products = await query
            .OrderByDescending(p => p.CreatedDate)
            .Select(p => new GetProductsResDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
            })
            .Skip((request.Request.PageIndex - 1) * request.Request.PageCount)
            .Take(request.Request.PageCount)
            .ToListAsync(cancellationToken);

        return new PaginationResDto<GetProductsResDto>(products, totalCount);
    }
}