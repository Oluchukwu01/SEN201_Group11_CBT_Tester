using Examcore.BusinessLogic.Models;
using Examcore.BusinessLogic.Services;
using Examcore.DataAccess.Exceptions;
using Examcore.Presentation.UI;

namespace Examcore.Presentation.Forms;

public sealed class TeacherDashboardForm : DashboardFormBase
{
    private readonly Teacher _teacher;
    private readonly TeacherDashboardService _dashboardService;
    private readonly QuestionBankService _questionBankService;

    public TeacherDashboardForm(
        Teacher teacher,
        TeacherDashboardService dashboardService,
        QuestionBankService questionBankService)
        : base(teacher, "Teacher", [
            ("▦", "Dashboard"),
            ("◇", "Question Bank"),
            ("▤", "Manage Examinations"),
            ("♙", "Students"),
            ("▧", "Results"),
            ("▥", "Gradebook")])
    {
        _teacher = teacher;
        _dashboardService = dashboardService;
        _questionBankService = questionBankService;
    }

    protected override bool TryRenderSection(string section)
    {
        if (section != "Question Bank")
        {
            return false;
        }

        ContentPanel.Controls.Add(new QuestionBankControl(_questionBankService));
        return true;
    }

    protected override void RenderDashboard()
    {
        try
        {
            TeacherDashboardData data = _dashboardService.GetDashboard(_teacher.Id);
            Panel stack = DashboardUi.CreateDashboardStack(ContentPanel);

            var intro = new Panel { Dock = DockStyle.Top, Height = 88, BackColor = Color.Transparent };
            Label greeting = UiTheme.Heading($"Good to see you, {_teacher.DisplayName.Split(' ')[0]}", 20f);
            greeting.Location = new Point(0, 0);
            Label helper = UiTheme.Body("Here is what's happening across your assessment workspace.", 9.5f);
            helper.Location = new Point(2, 55);
            intro.Controls.AddRange([greeting, helper]);
            stack.Controls.Add(intro);

            var metrics = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 145,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 4, 0, 10)
            };
            metrics.Controls.AddRange([
                DashboardUi.CreateMetricCard("Registered students", data.TotalStudents.ToString(), "♙", UiTheme.Purple),
                DashboardUi.CreateMetricCard("Examinations", data.TotalExaminations.ToString(), "▤", Color.FromArgb(57, 134, 194)),
                DashboardUi.CreateMetricCard("Question bank", data.TotalQuestions.ToString(), "◇", Color.FromArgb(221, 157, 65)),
                DashboardUi.CreateMetricCard("Active now", data.ActiveExaminations.ToString(), "●", UiTheme.Success)
            ]);
            stack.Controls.Add(metrics);

            var activity = DashboardUi.CreateSectionCard("Recent examination activity", "Your latest examinations");
            activity.Padding = new Padding(20, 18, 20, 16);
            var rows = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 64, 0, 0),
                Padding = new Padding(0)
            };
            rows.Top = 68;
            rows.Left = 20;
            rows.Width = Math.Max(400, activity.Width - 40);
            rows.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            activity.Controls.Add(rows);

            if (data.RecentExaminations.Count == 0)
            {
                rows.Controls.Add(DashboardUi.CreateEmptyState("No examinations have been created yet. Your examination activity will appear here."));
            }
            else
            {
                foreach (Examination examination in data.RecentExaminations)
                {
                    rows.Controls.Add(CreateExaminationRow(examination));
                }
            }

            DashboardUi.AddSection(stack, activity, 10);
            ContentPanel.Controls.Add(stack);
        }
        catch (DataAccessException)
        {
            ShowLoadError("ExamCore couldn't load your dashboard information from the local database.");
        }
    }

    private static Control CreateExaminationRow(Examination examination)
    {
        var row = new Panel
        {
            Height = 58,
            Width = 730,
            Margin = new Padding(0, 0, 0, 3),
            BackColor = Color.White
        };
        var marker = new Panel
        {
            BackColor = UiTheme.PurpleLight,
            Size = new Size(34, 34),
            Location = new Point(0, 10)
        };
        var icon = new Label
        {
            Text = "▤",
            ForeColor = UiTheme.Purple,
            Font = new Font("Segoe UI", 11f),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill
        };
        marker.Controls.Add(icon);
        var title = new Label
        {
            Text = examination.Title,
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold),
            ForeColor = UiTheme.Text,
            Location = new Point(48, 8)
        };
        var detail = new Label
        {
            Text = $"{examination.DurationMinutes} min  ·  {examination.QuestionIds.Count} questions",
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = UiTheme.Muted,
            Location = new Point(49, 31)
        };
        Label status = DashboardUi.CreateStatus(examination.Status.ToString(), examination.Status == ExaminationStatus.Published);
        status.Location = new Point(575, 16);
        row.Controls.AddRange([marker, title, detail, status]);
        return row;
    }

    private void ShowLoadError(string message)
    {
        var error = new Label
        {
            Text = message,
            AutoSize = true,
            ForeColor = UiTheme.Error,
            Font = new Font("Segoe UI", 10f),
            Padding = new Padding(18)
        };
        ContentPanel.Controls.Add(error);
    }
}
