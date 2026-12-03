namespace Examcore.BusinessLogic.Models;

public sealed class Student : User
{
    public Student() : base(UserRole.Student)
    {
    }

    public string StudentNumber { get; set; } = string.Empty;
}
