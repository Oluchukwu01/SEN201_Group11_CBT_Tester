using Examcore.BusinessLogic.Services;
using Examcore.DataAccess.Exceptions;
using Examcore.Presentation.UI;

namespace Examcore.Presentation.Forms;

public sealed class InitialTeacherSetupForm : Form
{
    private readonly AuthenticationService _authenticationService;
    private readonly TextBox _displayName = new();
    private readonly TextBox _username = new();
    private readonly TextBox _email = new();
    private readonly TextBox _department = new();
    private readonly TextBox _password = new();
    private readonly TextBox _confirmPassword = new();
    private readonly Label _error = new();
    private readonly RoundedButton _createButton;

    public InitialTeacherSetupForm(AuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
        _createButton = UiTheme.Button("Create teacher account", primary: true);

        Text = "ExamCore | First-time setup";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(520, 690);
        BackColor = UiTheme.Background;
        Font = new Font("Segoe UI", 9.5f);
        BuildLayout();
        AcceptButton = _createButton;
        _createButton.Click += CreateButton_Click;
    }

    public string CreatedUsername { get; private set; } = string.Empty;

    private void BuildLayout()
    {
        var card = UiTheme.Card();
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(18);
        card.Padding = new Padding(32, 24, 32, 24);
        Controls.Add(card);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 16,
            BackColor = Color.Transparent
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int row = 0; row < 14; row++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, row is 0 ? 52 : row is 1 ? 34 : row % 2 == 0 ? 26 : 40));
        }
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        card.Controls.Add(layout);

        layout.Controls.Add(UiTheme.Heading("Set up your teacher account", 19f), 0, 0);
        var description = UiTheme.Body("This one-time setup is only available while the local database has no accounts.", 9f);
        description.MaximumSize = new Size(410, 0);
        layout.Controls.Add(description, 0, 1);

        AddField(layout, _displayName, "Full name", 2);
        AddField(layout, _username, "Username", 4);
        AddField(layout, _email, "Email address", 6);
        AddField(layout, _department, "Department (optional)", 8);
        AddField(layout, _password, "Password (at least 10 characters)", 10, true);
        AddField(layout, _confirmPassword, "Confirm password", 12, true);

        _error.AutoSize = true;
        _error.ForeColor = UiTheme.Error;
        _error.Font = new Font("Segoe UI", 8.5f);
        layout.Controls.Add(_error, 0, 14);
        _createButton.Dock = DockStyle.Fill;
        layout.Controls.Add(_createButton, 0, 15);
    }

    private static void AddField(TableLayoutPanel layout, TextBox input, string labelText, int row, bool password = false)
    {
        var label = new Label
        {
            Text = labelText,
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold),
            ForeColor = UiTheme.Text,
            Margin = new Padding(0, 5, 0, 0)
        };
        input.Dock = DockStyle.Fill;
        input.BorderStyle = BorderStyle.FixedSingle;
        input.Font = new Font("Segoe UI", 9.5f);
        input.Margin = new Padding(0, 0, 0, 2);
        input.UseSystemPasswordChar = password;
        layout.Controls.Add(label, 0, row);
        layout.Controls.Add(input, 0, row + 1);
    }

    private void CreateButton_Click(object? sender, EventArgs e)
    {
        _error.Text = string.Empty;
        if (!string.Equals(_password.Text, _confirmPassword.Text, StringComparison.Ordinal))
        {
            _error.Text = "The passwords do not match.";
            return;
        }

        _createButton.Enabled = false;
        try
        {
            var teacher = _authenticationService.CreateInitialTeacher(
                _displayName.Text,
                _username.Text,
                _email.Text,
                _department.Text,
                _password.Text);
            CreatedUsername = teacher.Username;
            MessageBox.Show(this, "Your teacher account is ready. Sign in to open your dashboard.", "Account created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ArgumentException exception)
        {
            _error.Text = exception.Message;
        }
        catch (InvalidOperationException exception)
        {
            _error.Text = exception.Message;
        }
        catch (DataAccessException)
        {
            _error.Text = "The teacher account could not be saved to the local database.";
        }
        finally
        {
            _createButton.Enabled = true;
        }
    }
}
