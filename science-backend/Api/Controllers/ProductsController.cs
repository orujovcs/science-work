using Application.Common.Models;
using Application.Cqrs.Commands.Products.AddProduct;
using Application.Cqrs.Commands.Products.AddProduct.Dtos;
using Application.Cqrs.Commands.Products.DeleteProduct;
using Application.Cqrs.Commands.Products.DeleteProduct.Dtos;
using Application.Cqrs.Commands.Products.UpdateProduct;
using Application.Cqrs.Commands.Products.UpdateProduct.Dtos;
using Application.Cqrs.Queries.GetProducts;
using Application.Cqrs.Queries.GetProducts.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;


[Authorize]
public class ProductsController : BaseController
{

    [HttpGet]
    public async Task<GeneralResponse> GetProducts([FromQuery] GetProductsReqDto request)
    {
        GetProductsQuery query = new() { Request = request };
        PaginationResDto<GetProductsResDto> response = await Mediator.Send(query);
        return ReturnSuccess(response);
    }

    [HttpPost]
    public async Task<GeneralResponse> AddProduct([FromBody] AddProductReqDto request)
    {
        AddProductCommand command = new() { Request = request };
        Unit response = await Mediator.Send(command);
        return ReturnSuccess(response);
    }

    [HttpPut]
    public async Task<GeneralResponse> UpdateProduct([FromBody] UpdateProductReqDto request)
    {
        UpdateProductCommand command = new() { Request = request };
        Unit response = await Mediator.Send(command);
        return ReturnSuccess(response);
    }

    [HttpDelete]
    public async Task<GeneralResponse> DeleteProduct([FromBody] DeleteProductReqDto request)
    {
        DeleteProductCommand command = new() { Request = request };
        Unit response = await Mediator.Send(command);
        return ReturnSuccess(response);
    }
}

