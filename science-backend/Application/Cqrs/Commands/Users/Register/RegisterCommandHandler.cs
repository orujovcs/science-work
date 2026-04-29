using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Cqrs.Commands.Users.Register.Dtos;
using Domain.Entities;
using MediatR;

namespace Application.Cqrs.Commands.Users.Register;
public class RegisterCommandHandler
    (
        IUserRepository userRepository,
        RegisterCommandBusiness business,
        IJwtProvider jwtProvider
    ) : IRequestHandler<RegisterCommand, RegisterResDto>
{
    public async Task<RegisterResDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        User user = business.CreateUser(request.Request);
        await userRepository.AddUser(user);
        RegisterResDto response = new RegisterResDto()
        {
            UserId = user.Id,
            AccessToken = jwtProvider.GenerateToken(user),
        };
        return response;
    }
}
