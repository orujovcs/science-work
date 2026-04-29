using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;

namespace Application.Cqrs.Commands.Users.Login;
public class LoginCommandBusiness(IPasswordHasher passwordHasher) : IBusinessInjection
{
    public bool ValidatePassword(string password, string hash)
    {
        return passwordHasher.Verify(password, hash);
    }
}
