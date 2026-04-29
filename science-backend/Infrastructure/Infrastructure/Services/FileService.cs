using Application.Common.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using System.Text;

namespace Infrastructure.Infrastructure.Services;

public class FileService : IFileService
{
    public IFormFile ConvertHtmlToIFormFile(string htmlContent, string fileName)
    {
        // HTML string → UTF8 byte[]
        var bytes = Encoding.UTF8.GetBytes(htmlContent);

        // Byte-ları stream-ə yaz
        var stream = new MemoryStream(bytes);

        // IFormFile yarat (FormFile : IFormFile)
        var formFile = new FormFile(stream, 0, stream.Length, "file", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = "text/html"
        };

        return formFile;
    }
}
