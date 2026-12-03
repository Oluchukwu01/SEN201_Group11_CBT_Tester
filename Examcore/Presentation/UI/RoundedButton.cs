using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Examcore.Presentation.UI;

internal sealed class RoundedButton : Button
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal Color HoverColor { get; set; } = UiTheme.PurpleLight;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal Color BorderColor { get; set; } = UiTheme.Border;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal int CornerRadius { get; set; } = 10;
    private Color _normalColor;
    private bool _isHovered;

    public RoundedButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        _normalColor = BackColor;
        ResizeRedraw = true;
        MouseEnter += (_, _) =>
        {
            _isHovered = true;
            BackColor = HoverColor;
        };
        MouseLeave += (_, _) =>
        {
            _isHovered = false;
            BackColor = _normalColor;
        };
    }

    protected override void OnBackColorChanged(EventArgs e)
    {
        base.OnBackColorChanged(e);
        if (!_isHovered)
        {
            _normalColor = BackColor;
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        UpdateRoundedRegion();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle bounds = ClientRectangle;
        bounds.Width--;
        bounds.Height--;
        using GraphicsPath path = UiTheme.RoundedRectangle(bounds, CornerRadius);
        using var brush = new SolidBrush(BackColor);
        using var pen = new Pen(BorderColor);
        e.Graphics.FillPath(brush, path);
        if (BorderColor != BackColor)
        {
            e.Graphics.DrawPath(pen, path);
        }

        TextFormatFlags alignment = TextAlign switch
        {
            ContentAlignment.MiddleLeft or ContentAlignment.TopLeft or ContentAlignment.BottomLeft => TextFormatFlags.Left,
            ContentAlignment.MiddleRight or ContentAlignment.TopRight or ContentAlignment.BottomRight => TextFormatFlags.Right,
            _ => TextFormatFlags.HorizontalCenter
        };
        if (alignment == TextFormatFlags.Left)
        {
            bounds.X += Padding.Left;
            bounds.Width -= Padding.Left + Padding.Right;
        }

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            bounds,
            ForeColor,
            alignment | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
    }

    private void UpdateRoundedRegion()
    {
        if (Width < 2 || Height < 2)
        {
            return;
        }

        Rectangle bounds = ClientRectangle;
        bounds.Width--;
        bounds.Height--;
        using GraphicsPath path = UiTheme.RoundedRectangle(bounds, CornerRadius);
        Region = new Region(path);
    }
}
