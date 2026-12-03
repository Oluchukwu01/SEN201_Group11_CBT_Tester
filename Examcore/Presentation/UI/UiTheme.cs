using System.Drawing.Drawing2D;

namespace Examcore.Presentation.UI;

internal static class UiTheme
{
    public static readonly Color Navy = Color.FromArgb(24, 35, 67);
    public static readonly Color NavyLight = Color.FromArgb(36, 51, 91);
    public static readonly Color Purple = Color.FromArgb(112, 88, 214);
    public static readonly Color PurpleLight = Color.FromArgb(241, 238, 255);
    public static readonly Color Background = Color.FromArgb(246, 247, 251);
    public static readonly Color Surface = Color.White;
    public static readonly Color Text = Color.FromArgb(37, 45, 65);
    public static readonly Color Muted = Color.FromArgb(122, 130, 148);
    public static readonly Color Border = Color.FromArgb(229, 232, 240);
    public static readonly Color Success = Color.FromArgb(34, 148, 112);
    public static readonly Color Error = Color.FromArgb(195, 59, 76);

    public static Label Heading(string text, float size = 22f) => new()
    {
        Text = text,
        AutoSize = true,
        Font = new Font("Segoe UI Semibold", size, FontStyle.Bold),
        ForeColor = Text,
        Margin = new Padding(0)
    };

    public static Label Body(string text, float size = 10f) => new()
    {
        Text = text,
        AutoSize = true,
        Font = new Font("Segoe UI", size),
        ForeColor = Muted,
        Margin = new Padding(0)
    };

    public static RoundedPanel Card() => new()
    {
        BackColor = Surface,
        BorderColor = Border,
        CornerRadius = 14,
        Padding = new Padding(20),
        Margin = new Padding(0)
    };

    public static RoundedButton Button(string text, bool primary = false) => new()
    {
        Text = text,
        BackColor = primary ? Purple : Surface,
        ForeColor = primary ? Color.White : Text,
        HoverColor = primary ? Color.FromArgb(93, 70, 193) : PurpleLight,
        BorderColor = primary ? Purple : Border,
        Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold),
        Height = 44,
        Cursor = Cursors.Hand,
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0 }
    };

    public static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
    {
        int diameter = Math.Max(1, radius * 2);
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
