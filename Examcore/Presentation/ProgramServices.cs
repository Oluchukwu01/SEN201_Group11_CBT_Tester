using Examcore.BusinessLogic.Services;

namespace Examcore.Presentation;

public sealed class ProgramServices
{
    public ProgramServices(
        AuthenticationService authenticationService,
        TeacherDashboardService teacherDashboardService,
        StudentDashboardService studentDashboardService,
        QuestionBankService questionBankService)
    {
        AuthenticationService = authenticationService;
        TeacherDashboardService = teacherDashboardService;
        StudentDashboardService = studentDashboardService;
        QuestionBankService = questionBankService;
    }

    public AuthenticationService AuthenticationService { get; }
    public TeacherDashboardService TeacherDashboardService { get; }
    public StudentDashboardService StudentDashboardService { get; }
    public QuestionBankService QuestionBankService { get; }
}
