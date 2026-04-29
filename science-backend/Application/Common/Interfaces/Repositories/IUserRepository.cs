using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;
public interface IUserRepository : ICommonInjection
{
    Task AddUser(User user);
    Task<User> GetUserByPhoneNumber(string phoneNumber);
    Task<User> GetUserByEmail(string email);
}

