using Domain.CommonEntities;
using System.Text.RegularExpressions;

namespace Domain.Entities;
public class User : ISoftDelete, ICreationAudited, IModificationAudited, IDeletionAudited
{
    private User(Guid id, string phoneNumber, string passwordHash, string email)
    {
        Id = id;
        PhoneNumber = phoneNumber;
        PasswordHash = passwordHash;
        Email = email;
    }
    public Guid Id { get; set; }
    public string PhoneNumber { get; set; }
    public string PasswordHash { get; private set; }
    public string Email { get; private set; }
    public DateTime BirthDate { get; set; }
    public bool IsBlocked { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? CreatedDate { get; set; }
    public Guid? CreatedUserId { get; set; }
    public DateTime? LastModifiedDate { get; set; }
    public Guid? LastModifiedUserId { get; set; }
    public DateTime? DeletedDate { get; set; }
    public Guid? DeletedUserId { get; set; }


    public static User Create(string phoneNumber, string passwordHash, string email)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Phone number is required.", nameof(phoneNumber));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required.", nameof(passwordHash));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.", nameof(email));

        var phonePattern = @"^\+994\d{9}$";
        if (!Regex.IsMatch(phoneNumber, phonePattern))
            throw new ArgumentException("Invalid phone number format. Expected +994XXXXXXXXX.", nameof(phoneNumber));

        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new ArgumentException("Invalid email address.", nameof(email));

        return new User(Guid.NewGuid(), phoneNumber, passwordHash, email);
    }
}
