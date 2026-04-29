using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Cqrs.Commands.Users.Login.Dtos;
using Domain.Entities;
using MediatR;

namespace Application.Cqrs.Commands.Users.Login;

public class LoginCommandHandler
    (
        IUserRepository userRepository,
        LoginCommandBusiness business,
        IJwtProvider jwtProvider
    ) : IRequestHandler<LoginCommand, LoginResDto>
{
    public async Task<LoginResDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        User user = await userRepository.GetUserByPhoneNumber(request.Request.PhoneNumber) ?? throw new Exception("User not found.");
        bool isPasswordValid = business.ValidatePassword(request.Request.Password, user.PasswordHash);
        if (!isPasswordValid)
        {
            throw new Exception("Invalid credentials.");
        }
        string token = jwtProvider.GenerateToken(user);
        return new LoginResDto
        {
            AccessToken = token,
            UserId = user.Id,
        };
    }
}

