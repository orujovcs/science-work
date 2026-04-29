using Application.Common.Models;
using Application.Cqrs.Commands.Users.Login;
using Application.Cqrs.Commands.Users.Login.Dtos;
using Application.Cqrs.Commands.Users.Register;
using Application.Cqrs.Commands.Users.Register.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;
public class UserController : BaseController
{
    [HttpPost]
    public async Task<GeneralResponse> Register([FromBody] RegisterReqDto request)
    {
        RegisterCommand command = new() { Request = request };
        RegisterResDto response = await Mediator.Send(command);
        return ReturnSuccess(response);
    }

    [HttpPost]
    public async Task<GeneralResponse> Login([FromBody] LoginReqDto request)
    {
        LoginCommand command = new() { Request = request };
        LoginResDto response = await Mediator.Send(command);
        return ReturnSuccess(response);
    }
}
