namespace Examcore.BusinessLogic.Models;

public sealed class Teacher : User
{
    public Teacher() : base(UserRole.Teacher)
    {
    }

    public string Department { get; set; } = string.Empty;
}
