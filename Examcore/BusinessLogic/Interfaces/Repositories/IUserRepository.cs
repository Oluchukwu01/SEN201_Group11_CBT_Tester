using Examcore.BusinessLogic.Models;

namespace Examcore.BusinessLogic.Interfaces.Repositories;

public interface IUserRepository
{
    int Create(User user, string passwordHash);
    User? GetById(int id);
    User? GetByUsername(string username);
    string? GetPasswordHash(string username);
    IReadOnlyList<User> GetAll();
    void Update(User user);
    void Delete(int id);
}
