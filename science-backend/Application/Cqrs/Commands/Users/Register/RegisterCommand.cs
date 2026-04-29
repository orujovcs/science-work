using Application.Cqrs.Commands.Users.Register.Dtos;
using MediatR;

namespace Application.Cqrs.Commands.Users.Register;

public class RegisterCommand : IRequest<RegisterResDto>
{
    public RegisterReqDto Request { get; set; }
}

