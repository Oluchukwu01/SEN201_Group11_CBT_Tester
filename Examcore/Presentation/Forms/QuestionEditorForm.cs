using Examcore.BusinessLogic.Models;
using Examcore.BusinessLogic.Services;
using Examcore.DataAccess.Exceptions;
using Examcore.Presentation.UI;

namespace Examcore.Presentation.Forms;

internal sealed class QuestionEditorForm : Form
{
    private readonly QuestionBankService _questionBankService;
    private readonly Question? _questionToEdit;
    private readonly TextBox _questionText = new();
    private readonly TextBox[] _optionFields = [new(), new(), new(), new()];
    private readonly ComboBox _correctAnswer = new();
    private readonly NumericUpDown _points = new();
    private readonly Label _errorLabel = new();
    private readonly RoundedButton _saveButton;
    private readonly RoundedButton _cancelButton;

    public QuestionEditorForm(QuestionBankService questionBankService, Question? question = null)
    {
        _questionBankService = questionBankService;
        _questionToEdit = question;
        _saveButton = UiTheme.Button(question is null ? "Save question" : "Save changes", primary: true);
        _cancelButton = UiTheme.Button("Cancel");

        Text = question is null ? "Add question | ExamCore" : "Edit question | ExamCore";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(700, 720);
        BackColor = UiTheme.Background;
        Font = new Font("Segoe UI", 9.5f);
        BuildLayout();
        AcceptButton = _saveButton;
        CancelButton = _cancelButton;
        _saveButton.Click += SaveButton_Click;
        _cancelButton.DialogResult = DialogResult.Cancel;
    }

    private void BuildLayout()
    {
        var card = UiTheme.Card();
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(18);
        card.Padding = new Padding(26);
        Controls.Add(card);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 14,
            BackColor = Color.Transparent
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        for (int row = 0; row < 4; row++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        }
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        layout.Controls.Add(UiTheme.Heading(_questionToEdit is null ? "Add a multiple-choice question" : "Edit question", 18f), 0, 0);
        layout.Controls.Add(UiTheme.Body("Enter a question and four distinct options, then choose its correct answer.", 9f), 0, 1);

        ConfigureTextBox(_questionText, "Type the question here", multiline: true);
        layout.Controls.Add(_questionText, 0, 2);
        layout.Controls.Add(CreateLabel("Answer options"), 0, 3);

        for (int index = 0; index < _optionFields.Length; index++)
        {
            ConfigureTextBox(_optionFields[index], $"Option {(char)('A' + index)}");
            layout.Controls.Add(_optionFields[index], 0, 4 + index);
        }

        layout.Controls.Add(CreateLabel("Correct answer"), 0, 8);
        _correctAnswer.Dock = DockStyle.Fill;
        _correctAnswer.DropDownStyle = ComboBoxStyle.DropDownList;
        _correctAnswer.Font = new Font("Segoe UI", 9.5f);
        _correctAnswer.FlatStyle = FlatStyle.Flat;
        _correctAnswer.DisplayMember = nameof(AnswerOption.Label);
        _correctAnswer.SelectedIndexChanged += (_, _) => _errorLabel.Text = string.Empty;
        layout.Controls.Add(_correctAnswer, 0, 9);

        layout.Controls.Add(CreateLabel("Points"), 0, 10);
        _points.Dock = DockStyle.Left;
        _points.Width = 150;
        _points.Minimum = 0.01m;
        _points.Maximum = 1000m;
        _points.DecimalPlaces = 2;
        _points.Increment = 0.25m;
        _points.Font = new Font("Segoe UI", 9.5f);
        _points.ThousandsSeparator = true;
        layout.Controls.Add(_points, 0, 11);

        _errorLabel.AutoSize = true;
        _errorLabel.ForeColor = UiTheme.Error;
        _errorLabel.Font = new Font("Segoe UI", 8.5f);
        layout.Controls.Add(_errorLabel, 0, 12);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 3, 0, 0)
        };
        _saveButton.Size = new Size(150, 40);
        _cancelButton.Size = new Size(105, 40);
        actions.Controls.AddRange([_saveButton, _cancelButton]);
        layout.Controls.Add(actions, 0, 13);
        card.Controls.Add(layout);

        foreach (TextBox optionField in _optionFields)
        {
            optionField.TextChanged += (_, _) => RefreshAnswerOptions();
        }

        if (_questionToEdit is not null)
        {
            _points.Value = Math.Clamp(_questionToEdit.Points, _points.Minimum, _points.Maximum);
            _questionText.Text = _questionToEdit.Text;
            for (int index = 0; index < Math.Min(_optionFields.Length, _questionToEdit.Options.Count); index++)
            {
                _optionFields[index].Text = _questionToEdit.Options[index];
            }
            RefreshAnswerOptions();
            _correctAnswer.SelectedItem = _correctAnswer.Items
                .OfType<AnswerOption>()
                .FirstOrDefault(option => string.Equals(option.Value, _questionToEdit.CorrectAnswer, StringComparison.Ordinal));
        }
        else
        {
            RefreshAnswerOptions();
        }
    }

    private static Label CreateLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        ForeColor = UiTheme.Text,
        Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold),
        Margin = new Padding(0, 6, 0, 0)
    };

    private static void ConfigureTextBox(TextBox textBox, string placeholder, bool multiline = false)
    {
        textBox.Dock = DockStyle.Fill;
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.Font = new Font("Segoe UI", 9.5f);
        textBox.ForeColor = UiTheme.Text;
        textBox.Margin = new Padding(0, 3, 0, 5);
        textBox.PlaceholderText = placeholder;
        textBox.Multiline = multiline;
        textBox.ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None;
    }

    private void RefreshAnswerOptions()
    {
        string? selectedAnswer = (_correctAnswer.SelectedItem as AnswerOption)?.Value;
        _correctAnswer.BeginUpdate();
        _correctAnswer.Items.Clear();
        for (int index = 0; index < _optionFields.Length; index++)
        {
            string option = _optionFields[index].Text.Trim();
            if (!string.IsNullOrWhiteSpace(option))
            {
                _correctAnswer.Items.Add(new AnswerOption($"{(char)('A' + index)}. {option}", option));
            }
        }

        if (selectedAnswer is not null)
        {
            _correctAnswer.SelectedItem = _correctAnswer.Items
                .OfType<AnswerOption>()
                .FirstOrDefault(option => string.Equals(option.Value, selectedAnswer, StringComparison.Ordinal));
        }
        _correctAnswer.EndUpdate();
    }

    private sealed record AnswerOption(string Label, string Value)
    {
        public override string ToString() => Label;
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        _errorLabel.Text = string.Empty;
        string[] options = _optionFields.Select(field => field.Text).ToArray();
        if (_correctAnswer.SelectedItem is not AnswerOption selectedAnswer)
        {
            _errorLabel.Text = "Enter all four options and select the correct answer.";
            return;
        }

        if (_points.Value <= 0)
        {
            _errorLabel.Text = "Points must be greater than zero.";
            return;
        }

        _saveButton.Enabled = false;
        try
        {
            _questionBankService.SaveMultipleChoiceQuestion(
                _questionToEdit?.Id,
                _questionText.Text,
                options,
                selectedAnswer.Value,
                _points.Value);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ArgumentException exception)
        {
            _errorLabel.Text = exception.Message;
        }
        catch (KeyNotFoundException exception)
        {
            _errorLabel.Text = exception.Message;
        }
        catch (DataAccessException)
        {
            _errorLabel.Text = "The question could not be saved to the local database.";
        }
        finally
        {
            _saveButton.Enabled = true;
        }
    }
}
