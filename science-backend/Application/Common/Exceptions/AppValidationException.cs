using Application.Common.Models;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;

namespace Application.Common.Exceptions;

public sealed class AppValidationException : Exception
{
    public GeneralResponse Response { private set; get; }

    public AppValidationException(IEnumerable<ValidationFailure> failures)
        : base("Validation failed.")
    {
        List<GeneralMessage> messages = failures.Select(f => new GeneralMessage
        {
            TypeId=2,
            Message = f.ErrorMessage
        }).ToList();

        Response = new GeneralResponse(
            StatusCodes.Status400BadRequest, 
            "Validasiya xətası",
            messages: messages);
    }
}
