using Application.Cqrs.Commands.Users.Login.Dtos;
using MediatR;

namespace Application.Cqrs.Commands.Users.Login;
public class LoginCommand : IRequest<LoginResDto>
{
    public LoginReqDto Request { get; set; }
}
