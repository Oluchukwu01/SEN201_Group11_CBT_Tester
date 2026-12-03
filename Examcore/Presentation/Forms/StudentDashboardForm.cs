using Examcore.BusinessLogic.Models;
using Examcore.BusinessLogic.Services;
using Examcore.DataAccess.Exceptions;
using Examcore.Presentation.UI;

namespace Examcore.Presentation.Forms;

public sealed class StudentDashboardForm : DashboardFormBase
{
    private readonly Student _student;
    private readonly StudentDashboardService _dashboardService;

    public StudentDashboardForm(Student student, StudentDashboardService dashboardService)
        : base(student, "Student", [
            ("▦", "Dashboard"),
            ("◷", "Available Exams"),
            ("▧", "My Results"),
            ("♙", "Profile")])
    {
        _student = student;
        _dashboardService = dashboardService;
    }

    protected override void RenderDashboard()
    {
        try
        {
            StudentDashboardData data = _dashboardService.GetDashboard(_student.Id);
            Panel stack = DashboardUi.CreateDashboardStack(ContentPanel);

            var intro = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.Transparent };
            Label greeting = UiTheme.Heading($"Welcome, {_student.DisplayName.Split(' ')[0]}", 20f);
            greeting.Location = new Point(0, 1);
            Label helper = UiTheme.Body("Your learning and assessment overview, all in one place.", 9.5f);
            helper.Location = new Point(2, 34);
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
                DashboardUi.CreateMetricCard("Available exams", data.AvailableExaminations.Count.ToString(), "◷", UiTheme.Purple),
                DashboardUi.CreateMetricCard("In progress", data.OngoingExaminations.ToString(), "◌", Color.FromArgb(57, 134, 194)),
                DashboardUi.CreateMetricCard("Completed", data.CompletedExaminations.ToString(), "✓", UiTheme.Success)
            ]);
            stack.Controls.Add(metrics);

            var available = DashboardUi.CreateSectionCard("Available examinations", "Published exams available for you to take");
            available.Padding = new Padding(20, 18, 20, 16);
            var examRows = CreateRowsPanel(available, 66);
            if (data.AvailableExaminations.Count == 0)
            {
                examRows.Controls.Add(DashboardUi.CreateEmptyState("There are no examinations available right now. Check back later."));
            }
            else
            {
                foreach (Examination examination in data.AvailableExaminations.Take(5))
                {
                    examRows.Controls.Add(CreateAvailableExamRow(examination));
                }
            }
            DashboardUi.AddSection(stack, available, 14);

            var results = DashboardUi.CreateSectionCard("Recent results", "Your latest graded examinations");
            results.Padding = new Padding(20, 18, 20, 16);
            var resultRows = CreateRowsPanel(results, 66);
            if (data.RecentResults.Count == 0)
            {
                resultRows.Controls.Add(DashboardUi.CreateEmptyState("Your results will appear here after an examination has been graded."));
            }
            else
            {
                foreach (StudentResultSummary result in data.RecentResults)
                {
                    resultRows.Controls.Add(CreateResultRow(result));
                }
            }
            DashboardUi.AddSection(stack, results, 10);
            ContentPanel.Controls.Add(stack);
        }
        catch (DataAccessException)
        {
            var error = new Label
            {
                Text = "ExamCore couldn't load your dashboard information from the local database.",
                AutoSize = true,
                ForeColor = UiTheme.Error,
                Font = new Font("Segoe UI", 10f),
                Padding = new Padding(18)
            };
            ContentPanel.Controls.Add(error);
        }
    }

    private static FlowLayoutPanel CreateRowsPanel(Control parent, int top)
    {
        var rows = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent,
            Left = 20,
            Top = top,
            Width = Math.Max(400, parent.Width - 40),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            Padding = new Padding(0)
        };
        parent.Controls.Add(rows);
        return rows;
    }

    private static Control CreateAvailableExamRow(Examination examination)
    {
        var row = CreateRowBase();
        var title = new Label
        {
            Text = examination.Title,
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold),
            ForeColor = UiTheme.Text,
            Location = new Point(0, 7)
        };
        var detail = new Label
        {
            Text = $"{examination.DurationMinutes} minutes  ·  {examination.QuestionIds.Count} questions",
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = UiTheme.Muted,
            Location = new Point(1, 30)
        };
        var badge = DashboardUi.CreateStatus("AVAILABLE", true);
        badge.Location = new Point(585, 15);
        row.Controls.AddRange([title, detail, badge]);
        return row;
    }

    private static Control CreateResultRow(StudentResultSummary result)
    {
        var row = CreateRowBase();
        var title = new Label
        {
            Text = result.ExaminationTitle,
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold),
            ForeColor = UiTheme.Text,
            Location = new Point(0, 7)
        };
        var detail = new Label
        {
            Text = $"Graded {result.GradedAtUtc.ToLocalTime():dd MMM yyyy}",
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = UiTheme.Muted,
            Location = new Point(1, 30)
        };
        var score = new Label
        {
            Text = $"{result.Score:0.##} / {result.MaximumScore:0.##}",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold),
            ForeColor = UiTheme.Purple,
            Location = new Point(575, 17)
        };
        row.Controls.AddRange([title, detail, score]);
        return row;
    }

    private static Panel CreateRowBase() => new()
    {
        Height = 58,
        Width = 730,
        Margin = new Padding(0, 0, 0, 3),
        BackColor = Color.White
    };
}
