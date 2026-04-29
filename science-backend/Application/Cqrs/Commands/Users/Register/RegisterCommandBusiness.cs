using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Cqrs.Commands.Users.Register.Dtos;
using Domain.Entities;

namespace Application.Cqrs.Commands.Users.Register;
public class RegisterCommandBusiness(IPasswordHasher passwordHasher) : IBusinessInjection
{
    public string CreatePasswordHash(string password)
    {
        return passwordHasher.GenerateHash(password);
    }

    public User CreateUser(RegisterReqDto request)
    {
        return User.Create(
            request.PhoneNumber,
            CreatePasswordHash(request.Password),
            request.Email
        );
    }
}
