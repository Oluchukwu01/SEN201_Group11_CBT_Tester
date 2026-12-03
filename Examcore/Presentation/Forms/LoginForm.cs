using Examcore.BusinessLogic.Models;
using Examcore.BusinessLogic.Services;
using Examcore.DataAccess.Exceptions;
using Examcore.Presentation;
using Examcore.Presentation.UI;

namespace Examcore.Presentation.Forms;

public sealed class LoginForm : Form
{
    private readonly AuthenticationService _authenticationService;
    private readonly ProgramServices _services;
    private readonly TextBox _loginField = new();
    private readonly TextBox _passwordField = new();
    private readonly CheckBox _showPassword = new();
    private readonly Label _errorLabel = new();
    private readonly LinkLabel _setupLink = new();
    private readonly RoundedButton _loginButton;

    public LoginForm(ProgramServices services)
    {
        _services = services;
        _authenticationService = services.AuthenticationService;
        _loginButton = UiTheme.Button("Sign in", primary: true);

        Text = "ExamCore | Sign in";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(960, 640);
        Size = new Size(1160, 740);
        BackColor = UiTheme.Background;
        Font = new Font("Segoe UI", 10f);
        FormBorderStyle = FormBorderStyle.Sizable;

        BuildLayout();
        AcceptButton = _loginButton;
        _loginButton.Click += LoginButton_Click;
        _showPassword.CheckedChanged += (_, _) => _passwordField.UseSystemPasswordChar = !_showPassword.Checked;
        _setupLink.LinkClicked += SetupLink_LinkClicked;
        Shown += (_, _) => UpdateSetupLink();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(24),
            BackColor = UiTheme.Background
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
        Controls.Add(root);

        var welcomePanel = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.Navy, Padding = new Padding(48) };
        var brand = new Label
        {
            Text = "EXAMCORE",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 15f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(48, 48)
        };
        var brandMark = new Label
        {
            Text = "E",
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI Semibold", 17f, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = UiTheme.Purple,
            Size = new Size(42, 42),
            Location = new Point(0, 42)
        };
        var welcomeTitle = new Label
        {
            Text = "A smarter way\nto assess learning.",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 30f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(0, 150)
        };
        var welcomeText = new Label
        {
            Text = "A focused, reliable space for educators and students\nto make every assessment count.",
            AutoSize = true,
            Font = new Font("Segoe UI", 12f),
            ForeColor = Color.FromArgb(203, 210, 230),
            Location = new Point(2, 255)
        };
        var feature = new Label
        {
            Text = "●  Secure sign-in     ●  Offline-ready     ●  Built for learning",
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(203, 210, 230),
            Location = new Point(2, 340)
        };
        welcomePanel.Controls.AddRange([brandMark, brand, welcomeTitle, welcomeText, feature]);
        root.Controls.Add(welcomePanel, 0, 0);

        var formArea = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.Background, Padding = new Padding(56, 20, 32, 20) };
        root.Controls.Add(formArea, 1, 0);

        var card = UiTheme.Card();
        card.Dock = DockStyle.Fill;
        card.Padding = new Padding(36);
        formArea.Controls.Add(card);

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 12,
            BackColor = Color.Transparent,
            Padding = new Padding(2, 24, 2, 14)
        };
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        card.Controls.Add(fields);

        fields.Controls.Add(UiTheme.Heading("Welcome back", 23), 0, 0);
        fields.Controls.Add(UiTheme.Body("Sign in with your ExamCore account to continue.", 9.5f), 0, 1);
        fields.Controls.Add(CreateFieldLabel("Username or email"), 0, 2);
        ConfigureInput(_loginField, "Enter your username or email");
        fields.Controls.Add(_loginField, 0, 3);
        fields.Controls.Add(CreateFieldLabel("Password"), 0, 4);
        ConfigureInput(_passwordField, "Enter your password");
        _passwordField.UseSystemPasswordChar = true;
        fields.Controls.Add(_passwordField, 0, 5);

        _showPassword.Text = "Show password";
        _showPassword.AutoSize = true;
        _showPassword.ForeColor = UiTheme.Muted;
        _showPassword.Font = new Font("Segoe UI", 9f);
        fields.Controls.Add(_showPassword, 0, 6);

        _errorLabel.Text = string.Empty;
        _errorLabel.ForeColor = UiTheme.Error;
        _errorLabel.Font = new Font("Segoe UI", 9f);
        _errorLabel.AutoSize = true;
        fields.Controls.Add(_errorLabel, 0, 7);

        _loginButton.Dock = DockStyle.Fill;
        _loginButton.Text = "Sign in to ExamCore";
        fields.Controls.Add(_loginButton, 0, 8);

        var privacy = UiTheme.Body("Your account role determines which workspace you can access.", 8.5f);
        privacy.Dock = DockStyle.Bottom;
        fields.Controls.Add(privacy, 0, 10);

        _setupLink.Text = "First time here? Set up the first teacher account";
        _setupLink.AutoSize = true;
        _setupLink.Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold);
        _setupLink.LinkColor = UiTheme.Purple;
        _setupLink.ActiveLinkColor = UiTheme.Navy;
        _setupLink.Visible = false;
        fields.Controls.Add(_setupLink, 0, 11);
    }

    private static Label CreateFieldLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold),
        ForeColor = UiTheme.Text,
        TextAlign = ContentAlignment.BottomLeft,
        Margin = new Padding(0, 9, 0, 0)
    };

    private static void ConfigureInput(TextBox textBox, string placeholder)
    {
        textBox.Dock = DockStyle.Fill;
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.Font = new Font("Segoe UI", 10f);
        textBox.ForeColor = UiTheme.Text;
        textBox.Margin = new Padding(0, 1, 0, 1);
        textBox.PlaceholderText = placeholder;
    }

    private void UpdateSetupLink()
    {
        try
        {
            _setupLink.Visible = !_authenticationService.HasAnyAccounts();
        }
        catch (DataAccessException)
        {
            _setupLink.Visible = false;
            _errorLabel.Text = "ExamCore couldn't check the local account store.";
        }
    }

    private void SetupLink_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        try
        {
            using var setupForm = new InitialTeacherSetupForm(_authenticationService);
            if (setupForm.ShowDialog(this) == DialogResult.OK)
            {
                _loginField.Text = setupForm.CreatedUsername;
                _passwordField.Clear();
                _errorLabel.ForeColor = UiTheme.Success;
                _errorLabel.Text = "Account created. Sign in with your new password.";
                _passwordField.Focus();
                UpdateSetupLink();
            }
        }
        catch (DataAccessException)
        {
            _errorLabel.ForeColor = UiTheme.Error;
            _errorLabel.Text = "ExamCore couldn't access the local account store.";
        }
    }

    private void LoginButton_Click(object? sender, EventArgs e)
    {
        _errorLabel.Text = string.Empty;
        _errorLabel.ForeColor = UiTheme.Error;
        string login = _loginField.Text.Trim();
        string password = _passwordField.Text;
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            _errorLabel.Text = "Enter both your username/email and password.";
            return;
        }

        _loginButton.Enabled = false;
        try
        {
            User? user = _authenticationService.Authenticate(login, password);
            if (user is null)
            {
                _errorLabel.Text = "We couldn't verify those credentials. Check them and try again.";
                _passwordField.Clear();
                _passwordField.Focus();
                return;
            }

            Form dashboard = user.Role switch
            {
                UserRole.Teacher when user is Teacher teacher => new TeacherDashboardForm(teacher, _services.TeacherDashboardService, _services.QuestionBankService),
                UserRole.Student when user is Student student => new StudentDashboardForm(student, _services.StudentDashboardService),
                _ => throw new InvalidOperationException("The account has an unsupported role or account type.")
            };

            Hide();
            using (dashboard)
            {
                dashboard.ShowDialog(this);
            }

            _passwordField.Clear();
            _showPassword.Checked = false;
            Show();
            Activate();
        }
        catch (DataAccessException)
        {
            _errorLabel.Text = "ExamCore couldn't access the local database. Please try again.";
        }
        catch (InvalidOperationException exception)
        {
            MessageBox.Show(this, exception.Message, "Account Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _loginButton.Enabled = true;
        }
    }
}
