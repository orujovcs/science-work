namespace Application.Common.Interfaces.Services
{
    public interface IPasswordHasher
    {
        string GenerateHash(string password);
        bool Verify(string password, string hash);
    }
}