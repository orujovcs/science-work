using Application.Common.Models;

namespace Application.Common.Interfaces.Services
{
    public interface IJwtService
    {
        int GetLng();

        Guid? GetUserId();

        string GetUniqueName();

        string GetServiceName();

        string GetToken();

        List<GeneralMessageItem> GetMessages();

        void AddMessage(int messageCode, params string[] formatParameters);

        void ThrowException(int messageCode, params string[] formatParameters);
    }
}
