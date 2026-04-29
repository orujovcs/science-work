using Application.Common.Models;
using Application.Cqrs.Queries.GetProducts.Dtos;
using MediatR;

namespace Application.Cqrs.Queries.GetProducts;

public class GetProductsQuery : IRequest<PaginationResDto<GetProductsResDto>>
{
    public GetProductsReqDto Request { get; set; }
}