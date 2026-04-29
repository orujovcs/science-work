using Application.Common.Interfaces.Repositories;
using Microsoft.AspNetCore.Http;

namespace Application.Common.Interfaces.Services;

public interface IFileService : ICommonInjection
{
    IFormFile ConvertHtmlToIFormFile(string htmlContent, string fileName);
}
