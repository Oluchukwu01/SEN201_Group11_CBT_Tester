using Examcore.BusinessLogic.Models;
using Examcore.BusinessLogic.Services;
using Examcore.DataAccess.Exceptions;
using Examcore.Presentation.UI;

namespace Examcore.Presentation.Forms;

internal sealed class QuestionBankControl : UserControl
{
    private readonly QuestionBankService _questionBankService;
    private readonly TextBox _searchField = new();
    private readonly DataGridView _questionGrid = new();
    private readonly Label _statusLabel = new();
    private IReadOnlyList<Question> _questions = [];

    public QuestionBankControl(QuestionBankService questionBankService)
    {
        _questionBankService = questionBankService;
        Dock = DockStyle.Fill;
        BackColor = UiTheme.Background;
        BuildLayout();
        LoadQuestions();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = UiTheme.Background,
            Padding = new Padding(0)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        Controls.Add(root);

        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Color.Transparent,
            Padding = new Padding(0)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        header.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));

        var heading = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        Label title = UiTheme.Heading("Question Bank", 20f);
        title.Location = new Point(0, 0);
        Label subtitle = UiTheme.Body("Create, review and maintain your multiple-choice questions.", 9f);
        subtitle.Location = new Point(2, 34);
        heading.Controls.AddRange([title, subtitle]);
        header.Controls.Add(heading, 0, 0);
        header.SetColumnSpan(heading, 2);

        var addButton = UiTheme.Button("+  Add Question", primary: true);
        addButton.Dock = DockStyle.Fill;
        addButton.Margin = new Padding(0, 2, 12, 2);
        addButton.Click += (_, _) => OpenEditor(null);
        header.Controls.Add(addButton, 0, 1);

        _searchField.PlaceholderText = "Search question text or answer options...";
        _searchField.Font = new Font("Segoe UI", 9.5f);
        _searchField.BorderStyle = BorderStyle.FixedSingle;
        _searchField.Dock = DockStyle.Fill;
        _searchField.Margin = new Padding(0, 5, 0, 5);
        _searchField.TextChanged += (_, _) => ApplySearch();
        header.Controls.Add(_searchField, 1, 1);

        root.Controls.Add(header, 0, 0);

        var tableCard = UiTheme.Card();
        tableCard.Dock = DockStyle.Fill;
        tableCard.Padding = new Padding(12);
        root.Controls.Add(tableCard, 0, 1);

        ConfigureGrid();
        var tableLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.White,
            Padding = new Padding(0)
        };
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        tableLayout.Controls.Add(_questionGrid, 0, 0);
        tableLayout.Controls.Add(CreateActionButtons(), 0, 1);
        tableCard.Controls.Add(tableLayout);

        _statusLabel.AutoSize = true;
        _statusLabel.Font = new Font("Segoe UI", 8.5f);
        _statusLabel.ForeColor = UiTheme.Muted;
        _statusLabel.Dock = DockStyle.Fill;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        root.Controls.Add(_statusLabel, 0, 2);
    }

    private void ConfigureGrid()
    {
        _questionGrid.Dock = DockStyle.Fill;
        _questionGrid.BackgroundColor = Color.White;
        _questionGrid.BorderStyle = BorderStyle.None;
        _questionGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _questionGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _questionGrid.EnableHeadersVisualStyles = false;
        _questionGrid.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.Navy;
        _questionGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        _questionGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold);
        _questionGrid.ColumnHeadersHeight = 42;
        _questionGrid.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
        _questionGrid.DefaultCellStyle.ForeColor = UiTheme.Text;
        _questionGrid.DefaultCellStyle.SelectionBackColor = UiTheme.PurpleLight;
        _questionGrid.DefaultCellStyle.SelectionForeColor = UiTheme.Text;
        _questionGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 253);
        _questionGrid.RowTemplate.Height = 54;
        _questionGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        _questionGrid.AllowUserToAddRows = false;
        _questionGrid.AllowUserToDeleteRows = false;
        _questionGrid.AllowUserToResizeRows = false;
        _questionGrid.MultiSelect = false;
        _questionGrid.ReadOnly = true;
        _questionGrid.RowHeadersVisible = false;
        _questionGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _questionGrid.AutoGenerateColumns = false;
        _questionGrid.Columns.Add(CreateColumn("Question", "Question", 34));
        _questionGrid.Columns.Add(CreateColumn("Options", "Options A-D", 38));
        _questionGrid.Columns.Add(CreateColumn("CorrectAnswer", "Correct answer", 18));
        _questionGrid.Columns.Add(CreateColumn("Points", "Points", 10));
        _questionGrid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
            {
                EditSelectedQuestion();
            }
        };
    }

    private static DataGridViewTextBoxColumn CreateColumn(string propertyName, string header, int widthPercent) => new()
    {
        DataPropertyName = propertyName,
        HeaderText = header,
        FillWeight = widthPercent,
        MinimumWidth = 75,
        SortMode = DataGridViewColumnSortMode.NotSortable
    };

    private void LoadQuestions()
    {
        try
        {
            _questions = _questionBankService.GetAllQuestions();
            ApplySearch();
        }
        catch (DataAccessException)
        {
            _statusLabel.ForeColor = UiTheme.Error;
            _statusLabel.Text = "Could not load questions from the local database.";
            _questionGrid.Rows.Clear();
        }
    }

    private void ApplySearch()
    {
        string search = _searchField.Text.Trim();
        IEnumerable<Question> filtered = _questions;
        if (!string.IsNullOrWhiteSpace(search))
        {
            filtered = filtered.Where(question =>
                question.Text.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                question.Options.Any(option => option.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                question.CorrectAnswer.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        _questionGrid.Rows.Clear();
        foreach (Question question in filtered.OrderBy(question => question.Id))
        {
            string options = string.Join(Environment.NewLine,
                question.Options.Select((option, index) => $"{(char)('A' + index)}. {option}"));
            int rowIndex = _questionGrid.Rows.Add(question.Text, options, question.CorrectAnswer, question.Points.ToString("0.##"));
            _questionGrid.Rows[rowIndex].Tag = question.Id;
        }

        _statusLabel.ForeColor = UiTheme.Muted;
        _statusLabel.Text = $"Showing {_questionGrid.Rows.Count} of {_questions.Count} question(s). Double-click a row to edit.";
    }

    private void OpenEditor(Question? question)
    {
        using var editor = new QuestionEditorForm(_questionBankService, question);
        if (editor.ShowDialog(FindForm()) == DialogResult.OK)
        {
            LoadQuestions();
        }
    }

    private void EditSelectedQuestion()
    {
        if (_questionGrid.CurrentRow?.Tag is not int questionId)
        {
            MessageBox.Show(FindForm(), "Select a question to edit.", "Question Bank", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Question? question = _questions.FirstOrDefault(item => item.Id == questionId);
        if (question is not null)
        {
            OpenEditor(question);
        }
    }

    private void DeleteSelectedQuestion()
    {
        if (_questionGrid.CurrentRow?.Tag is not int questionId)
        {
            MessageBox.Show(FindForm(), "Select a question to delete.", "Question Bank", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Question? question = _questions.FirstOrDefault(item => item.Id == questionId);
        if (question is null)
        {
            LoadQuestions();
            return;
        }

        DialogResult confirmation = MessageBox.Show(
            FindForm(),
            $"Delete this question?\n\n{question.Text}\n\nThis action cannot be undone.",
            "Confirm question deletion",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _questionBankService.DeleteQuestion(questionId);
            LoadQuestions();
        }
        catch (DataAccessException)
        {
            MessageBox.Show(FindForm(), "This question could not be deleted. It may already be used in an examination.", "Unable to delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (KeyNotFoundException exception)
        {
            MessageBox.Show(FindForm(), exception.Message, "Question not found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadQuestions();
        }
    }

    private FlowLayoutPanel CreateActionButtons()
    {
        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 50,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.White,
            Padding = new Padding(0, 5, 0, 0)
        };
        var editButton = UiTheme.Button("Edit selected");
        editButton.Size = new Size(135, 38);
        editButton.Click += (_, _) => EditSelectedQuestion();
        var deleteButton = UiTheme.Button("Delete selected");
        deleteButton.Size = new Size(140, 38);
        deleteButton.ForeColor = UiTheme.Error;
        deleteButton.Click += (_, _) => DeleteSelectedQuestion();
        actions.Controls.AddRange([editButton, deleteButton]);
        return actions;
    }
}
