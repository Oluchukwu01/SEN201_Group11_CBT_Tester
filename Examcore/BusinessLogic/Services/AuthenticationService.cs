using Examcore.BusinessLogic.Interfaces.Repositories;
using Examcore.BusinessLogic.Models;
using Examcore.BusinessLogic.Security;
using System.Net.Mail;

namespace Examcore.BusinessLogic.Services;

public sealed class AuthenticationService
{
    private readonly IUserRepository _userRepository;

    public AuthenticationService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public bool HasAnyAccounts() => _userRepository.GetAll().Count > 0;

    public Teacher CreateInitialTeacher(string displayName, string username, string email, string department, string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        displayName = displayName.Trim();
        username = username.Trim();
        email = email.Trim();
        if (displayName.Length > 120 || username.Length > 60 || email.Length > 254)
        {
            throw new ArgumentException("Please keep the name, username, and email within the allowed length.");
        }

        if (!MailAddress.TryCreate(email, out MailAddress? parsedEmail) ||
            !string.Equals(parsedEmail.Address, email, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Enter a valid email address.");
        }

        if (password.Length < 10)
        {
            throw new ArgumentException("Choose a password with at least 10 characters.");
        }

        if (HasAnyAccounts())
        {
            throw new InvalidOperationException("Initial teacher setup is only available before the first account is created.");
        }

        var teacher = new Teacher
        {
            DisplayName = displayName,
            Username = username,
            Email = email,
            Department = department.Trim()
        };
        teacher.Id = _userRepository.Create(teacher, PasswordHasher.HashPassword(password));
        return teacher;
    }

    public User? Authenticate(string usernameOrEmail, string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(usernameOrEmail);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        string login = usernameOrEmail.Trim();
        User? user = _userRepository.GetByUsername(login) ??
            _userRepository.GetAll().FirstOrDefault(candidate =>
                string.Equals(candidate.Email, login, StringComparison.OrdinalIgnoreCase));

        if (user is null)
        {
            return null;
        }

        string? storedHash = _userRepository.GetPasswordHash(user.Username);
        return storedHash is not null && PasswordHasher.VerifyPassword(password, storedHash)
            ? user
            : null;
    }
}
