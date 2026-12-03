using Examcore.BusinessLogic.Models;
using Examcore.Presentation.UI;

namespace Examcore.Presentation.Forms;

public abstract class DashboardFormBase : Form
{
    private readonly User _user;
    private readonly string _roleName;
    private readonly IReadOnlyList<(string Icon, string Title)> _navigation;
    private readonly Panel _contentPanel = new();
    private readonly Label _pageTitle = new();
    private readonly List<RoundedButton> _navigationButtons = [];

    protected DashboardFormBase(User user, string roleName, IReadOnlyList<(string Icon, string Title)> navigation)
    {
        _user = user;
        _roleName = roleName;
        _navigation = navigation;

        Text = $"ExamCore | {roleName} workspace";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(1080, 680);
        Size = new Size(1320, 820);
        BackColor = UiTheme.Background;
        Font = new Font("Segoe UI", 9.5f);
        BuildShell();
        Shown += (_, _) => Navigate("Dashboard");
    }

    protected Panel ContentPanel => _contentPanel;

    protected abstract void RenderDashboard();

    protected virtual bool TryRenderSection(string section) => false;

    private void BuildShell()
    {
        var sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 248,
            BackColor = UiTheme.Navy,
            Padding = new Padding(17, 20, 17, 18)
        };
        Controls.Add(sidebar);

        var brandPanel = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = Color.Transparent };
        var mark = new Label
        {
            Text = "E",
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI Semibold", 17f, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = UiTheme.Purple,
            Size = new Size(38, 38),
            Location = new Point(2, 4)
        };
        var brand = new Label
        {
            Text = "ExamCore",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 16f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(50, 5)
        };
        var subBrand = new Label
        {
            Text = "ASSESSMENT WORKSPACE",
            AutoSize = true,
            Font = new Font("Segoe UI", 7.5f),
            ForeColor = Color.FromArgb(166, 177, 205),
            Location = new Point(51, 34)
        };
        brandPanel.Controls.AddRange([mark, brand, subBrand]);
        sidebar.Controls.Add(brandPanel);

        var logoutButton = CreateNavigationButton("↪", "Log out");
        logoutButton.Dock = DockStyle.Bottom;
        logoutButton.Click += (_, _) => Close();
        sidebar.Controls.Add(logoutButton);

        var navigationPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 16, 0, 0)
        };
        sidebar.Controls.Add(navigationPanel);
        sidebar.Controls.SetChildIndex(navigationPanel, 1);

        foreach ((string icon, string title) in _navigation)
        {
            RoundedButton button = CreateNavigationButton(icon, title);
            button.Click += (_, _) => Navigate(title);
            _navigationButtons.Add(button);
            navigationPanel.Controls.Add(button);
        }

        var mainPanel = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.Background };
        Controls.Add(mainPanel);
        Controls.SetChildIndex(mainPanel, 0);

        var topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 92,
            BackColor = Color.White,
            Padding = new Padding(32, 18, 30, 18)
        };
        mainPanel.Controls.Add(topBar);

        _pageTitle.AutoSize = true;
        _pageTitle.Text = "Dashboard";
        _pageTitle.Font = new Font("Segoe UI Semibold", 18f, FontStyle.Bold);
        _pageTitle.ForeColor = UiTheme.Text;
        _pageTitle.Location = new Point(32, 14);
        topBar.Controls.Add(_pageTitle);

        var welcome = new Label
        {
            Text = $"Welcome back, {_user.DisplayName}",
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = UiTheme.Muted,
            Location = new Point(34, 49)
        };
        topBar.Controls.Add(welcome);

        var roleBadge = new Label
        {
            Text = _roleName.ToUpperInvariant(),
            AutoSize = true,
            BackColor = UiTheme.PurpleLight,
            ForeColor = UiTheme.Purple,
            Font = new Font("Segoe UI Semibold", 8f, FontStyle.Bold),
            Padding = new Padding(10, 6, 10, 6),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(topBar.Width - 145, 28)
        };
        topBar.Controls.Add(roleBadge);
        topBar.Resize += (_, _) => roleBadge.Left = topBar.ClientSize.Width - roleBadge.Width - 30;

        _contentPanel.Dock = DockStyle.Fill;
        _contentPanel.AutoScroll = true;
        _contentPanel.Padding = new Padding(30, 24, 30, 28);
        _contentPanel.BackColor = UiTheme.Background;
        mainPanel.Controls.Add(_contentPanel);
    }

    private RoundedButton CreateNavigationButton(string icon, string title)
    {
        return new RoundedButton
        {
            Text = $"{icon}    {title}",
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9.5f),
            BackColor = UiTheme.Navy,
            HoverColor = UiTheme.NavyLight,
            ForeColor = Color.FromArgb(220, 226, 241),
            BorderColor = UiTheme.Navy,
            Height = 44,
            Width = 210,
            Margin = new Padding(0, 4, 0, 4),
            Padding = new Padding(12, 0, 0, 0),
            CornerRadius = 9
        };
    }

    private void Navigate(string section)
    {
        _pageTitle.Text = section;
        foreach (RoundedButton button in _navigationButtons)
        {
            button.BackColor = button.Text.EndsWith(section, StringComparison.Ordinal)
                ? UiTheme.NavyLight
                : UiTheme.Navy;
            button.ForeColor = button.Text.EndsWith(section, StringComparison.Ordinal)
                ? Color.White
                : Color.FromArgb(220, 226, 241);
            button.BorderColor = button.Text.EndsWith(section, StringComparison.Ordinal)
                ? UiTheme.Purple
                : UiTheme.Navy;
        }

        _contentPanel.SuspendLayout();
        _contentPanel.Controls.Clear();
        if (section == "Dashboard")
        {
            RenderDashboard();
        }
        else if (!TryRenderSection(section))
        {
            RenderComingSoon(section);
        }
        _contentPanel.ResumeLayout();
    }

    private void RenderComingSoon(string section)
    {
        var panel = UiTheme.Card();
        panel.Dock = DockStyle.Top;
        panel.Height = 205;
        var title = UiTheme.Heading($"{section} is coming soon", 20f);
        title.Location = new Point(25, 30);
        var description = UiTheme.Body("This area will be available in a later ExamCore development phase. Your current workspace and account are unchanged.", 10f);
        description.MaximumSize = new Size(620, 0);
        description.Location = new Point(27, 74);
        var returnButton = UiTheme.Button("Return to dashboard", primary: true);
        returnButton.Size = new Size(190, 42);
        returnButton.Location = new Point(25, 125);
        returnButton.Click += (_, _) => Navigate("Dashboard");
        panel.Controls.AddRange([title, description, returnButton]);
        _contentPanel.Controls.Add(panel);
    }
}
