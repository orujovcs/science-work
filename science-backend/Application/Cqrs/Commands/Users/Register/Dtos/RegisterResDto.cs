namespace Application.Cqrs.Commands.Users.Register.Dtos
{
    public class RegisterResDto
    {
        public string AccessToken { get; set; }
        public Guid UserId { get; set; }
    }
}
