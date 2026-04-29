namespace Application.Cqrs.Commands.Users.Login.Dtos;
public class LoginResDto
{
    public string AccessToken { get; set; }
    public Guid UserId { get; set; }
}
