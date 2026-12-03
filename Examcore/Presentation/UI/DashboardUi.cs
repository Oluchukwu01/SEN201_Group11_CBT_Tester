namespace Examcore.Presentation.UI;

internal static class DashboardUi
{
    public static Control CreateMetricCard(string caption, string value, string icon, Color accent)
    {
        RoundedPanel card = UiTheme.Card();
        card.Size = new Size(225, 126);
        card.Margin = new Padding(0, 0, 15, 14);

        var iconTile = new Label
        {
            Text = icon,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI Semibold", 12f, FontStyle.Bold),
            ForeColor = accent,
            BackColor = Color.FromArgb(248, 247, 253),
            Size = new Size(38, 38),
            Location = new Point(18, 17)
        };
        var number = new Label
        {
            Text = value,
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 24f, FontStyle.Bold),
            ForeColor = UiTheme.Text,
            Location = new Point(18, 60)
        };
        var label = new Label
        {
            Text = caption,
            AutoSize = true,
            Font = new Font("Segoe UI", 9f),
            ForeColor = UiTheme.Muted,
            Location = new Point(83, 73)
        };
        card.Controls.AddRange([iconTile, number, label]);
        return card;
    }

    public static RoundedPanel CreateSectionCard(string title, string subtitle)
    {
        var card = UiTheme.Card();
        card.Dock = DockStyle.Top;
        card.AutoSize = true;
        card.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        card.Padding = new Padding(20);

        var heading = UiTheme.Heading(title, 14f);
        heading.Location = new Point(20, 18);
        var subheading = UiTheme.Body(subtitle, 8.5f);
        subheading.Location = new Point(21, 45);
        card.Controls.AddRange([heading, subheading]);
        return card;
    }

    public static Label CreateEmptyState(string text) => new()
    {
        Text = text,
        AutoSize = true,
        MaximumSize = new Size(680, 0),
        Font = new Font("Segoe UI", 9.5f),
        ForeColor = UiTheme.Muted,
        Padding = new Padding(0, 12, 0, 8)
    };

    public static Panel CreateDashboardStack(Panel parent)
    {
        var stack = new Panel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent,
            Padding = new Padding(0)
        };
        parent.Controls.Add(stack);
        return stack;
    }

    public static void AddSection(Panel stack, RoundedPanel section, int gap = 18)
    {
        var wrapper = new Panel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(0, 0, 0, gap),
            BackColor = Color.Transparent
        };
        wrapper.Controls.Add(section);
        stack.Controls.Add(wrapper);
    }

    public static Label CreateStatus(string text, bool success)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 8f, FontStyle.Bold),
            ForeColor = success ? UiTheme.Success : UiTheme.Purple,
            BackColor = success ? Color.FromArgb(233, 248, 242) : UiTheme.PurpleLight,
            Padding = new Padding(8, 4, 8, 4)
        };
    }
}
