using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PomodoroGlobal
{
    internal static class Theme
    {
        public static readonly Color Background = Color.FromArgb(255, 255, 255);
        public static readonly Color SurfaceMuted = Color.FromArgb(246, 247, 249);
        public static readonly Color SurfaceHover = Color.FromArgb(237, 239, 243);
        public static readonly Color TabBar = Color.FromArgb(243, 244, 246);
        public static readonly Color Border = Color.FromArgb(228, 231, 236);
        public static readonly Color Text = Color.FromArgb(31, 35, 40);
        public static readonly Color TextMuted = Color.FromArgb(107, 114, 128);
        public static readonly Color TextFaint = Color.FromArgb(150, 156, 166);
        public static readonly Color Focus = Color.FromArgb(229, 83, 61);
        public static readonly Color Break = Color.FromArgb(47, 158, 114);
        public static readonly Color Track = Color.FromArgb(236, 238, 242);
        public const string FontFamily = "Microsoft YaHei UI";
        public const string MonoFontFamily = "Segoe UI";
    }

    internal static class Draw
    {
        public static GraphicsPath RoundedRect(RectangleF rect, float radius)
        {
            if (radius < 0.5f)
            {
                radius = 0.5f;
            }
            float diameter = radius * 2f;
            if (diameter > rect.Width)
            {
                diameter = rect.Width;
            }
            if (diameter > rect.Height)
            {
                diameter = rect.Height;
            }
            GraphicsPath path = new GraphicsPath();
            RectangleF arc = new RectangleF(rect.X, rect.Y, diameter, diameter);
            path.AddArc(arc, 180, 90);
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = rect.X;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void FillRounded(Graphics graphics, RectangleF rect, float radius, Color color)
        {
            using (GraphicsPath path = RoundedRect(rect, radius))
            using (SolidBrush brush = new SolidBrush(color))
            {
                graphics.FillPath(brush, path);
            }
        }

        public static void DrawRoundedBorder(Graphics graphics, RectangleF rect, float radius, Color color, float width)
        {
            using (GraphicsPath path = RoundedRect(rect, radius))
            using (Pen pen = new Pen(color, width))
            {
                graphics.DrawPath(pen, path);
            }
        }

        public static Color Mix(Color from, Color to, double amount)
        {
            if (amount < 0.0)
            {
                amount = 0.0;
            }
            if (amount > 1.0)
            {
                amount = 1.0;
            }
            return Color.FromArgb(
                (int)(from.R + (to.R - from.R) * amount),
                (int)(from.G + (to.G - from.G) * amount),
                (int)(from.B + (to.B - from.B) * amount));
        }
    }

    internal static class TomatoRenderer
    {
        public static void Draw(Graphics graphics, RectangleF rect)
        {
            float scale = Math.Min(rect.Width / 64f, rect.Height / 64f);
            GraphicsState state = graphics.Save();
            graphics.TranslateTransform(
                rect.X + (rect.Width - 64f * scale) / 2f,
                rect.Y + (rect.Height - 64f * scale) / 2f);
            graphics.ScaleTransform(scale, scale);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath body = new GraphicsPath())
            {
                body.AddEllipse(6f, 13f, 52f, 43f);
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    new PointF(0f, 13f),
                    new PointF(0f, 56f),
                    Color.FromArgb(242, 104, 79),
                    Color.FromArgb(216, 63, 42)))
                {
                    graphics.FillPath(brush, body);
                }
            }

            using (Pen highlight = new Pen(Color.FromArgb(110, 255, 192, 172), 3f))
            {
                highlight.StartCap = LineCap.Round;
                highlight.EndCap = LineCap.Round;
                graphics.DrawArc(highlight, 13f, 21f, 34f, 30f, 200f, 70f);
            }

            PointF[] leaf = new PointF[]
            {
                new PointF(32f, 6f), new PointF(37f, 17f), new PointF(50f, 13f),
                new PointF(42f, 24f), new PointF(50f, 32f), new PointF(36f, 28f),
                new PointF(32f, 36f), new PointF(28f, 28f), new PointF(14f, 32f),
                new PointF(22f, 24f), new PointF(14f, 13f), new PointF(27f, 17f)
            };
            using (SolidBrush leafBrush = new SolidBrush(Color.FromArgb(63, 155, 85)))
            {
                graphics.FillPolygon(leafBrush, leaf);
            }
            using (Pen leafPen = new Pen(Color.FromArgb(44, 122, 66), 1.6f))
            {
                leafPen.LineJoin = LineJoin.Round;
                graphics.DrawPolygon(leafPen, leaf);
            }
            using (Pen stem = new Pen(Color.FromArgb(44, 122, 66), 3f))
            {
                stem.StartCap = LineCap.Round;
                stem.EndCap = LineCap.Round;
                graphics.DrawLine(stem, 32f, 17f, 32f, 4f);
            }

            using (SolidBrush clockFace = new SolidBrush(Color.White))
            {
                graphics.FillEllipse(clockFace, 17f, 26f, 30f, 30f);
            }
            using (Pen hand = new Pen(Color.FromArgb(216, 63, 42), 2.2f))
            {
                hand.StartCap = LineCap.Round;
                hand.EndCap = LineCap.Round;
                graphics.DrawLine(hand, 32f, 41f, 32f, 31f);
                graphics.DrawLine(hand, 32f, 41f, 40f, 46f);
            }
            using (SolidBrush pin = new SolidBrush(Color.FromArgb(216, 63, 42)))
            {
                graphics.FillEllipse(pin, 30f, 39f, 4f, 4f);
            }

            graphics.Restore(state);
        }
    }

    internal enum ButtonGlyph
    {
        None,
        Play,
        Pause,
        Reset,
        Plus,
        Minus,
        Close,
        Pin,
        Volume,
        VolumeMute
    }

    internal class CustomButton : Control
    {
        private bool hover;
        private bool pressed;

        protected bool Hover
        {
            get { return hover; }
        }

        protected bool Pressed
        {
            get { return pressed; }
        }

        public CustomButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.Selectable,
                true);
            SetStyle(ControlStyles.StandardClick | ControlStyles.StandardDoubleClick, false);
            BackColor = Theme.Background;
            Cursor = Cursors.Hand;
            TabStop = true;
            AccessibleRole = AccessibleRole.PushButton;
            Font = new Font(Theme.FontFamily, 9.5f, FontStyle.Regular);
            ForeColor = Theme.Text;
        }

        public void PerformClick()
        {
            OnClick(EventArgs.Empty);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hover = false;
            pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                pressed = true;
                if (CanFocus)
                {
                    Focus();
                }
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            bool raiseClick = pressed && e.Button == MouseButtons.Left && ClientRectangle.Contains(e.Location);
            pressed = false;
            Invalidate();
            base.OnMouseUp(e);
            if (raiseClick)
            {
                OnClick(EventArgs.Empty);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }
            base.OnKeyDown(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            Invalidate();
            base.OnFontChanged(e);
        }

        protected override void OnForeColorChanged(EventArgs e)
        {
            Invalidate();
            base.OnForeColorChanged(e);
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            Invalidate();
            base.OnBackColorChanged(e);
        }
    }

    internal sealed class ModernButton : CustomButton
    {
        private bool accent;
        private bool subtle;
        private bool ghost;
        private bool toggled;
        private ButtonGlyph glyph = ButtonGlyph.None;
        private int cornerRadius = 10;

        public bool Accent
        {
            get { return accent; }
            set { accent = value; Invalidate(); }
        }

        public bool Subtle
        {
            get { return subtle; }
            set { subtle = value; Invalidate(); }
        }

        public bool Ghost
        {
            get { return ghost; }
            set { ghost = value; Invalidate(); }
        }

        public bool Toggled
        {
            get { return toggled; }
            set { toggled = value; Invalidate(); }
        }

        public ButtonGlyph Glyph
        {
            get { return glyph; }
            set { glyph = value; Invalidate(); }
        }

        public int CornerRadius
        {
            get { return cornerRadius; }
            set { cornerRadius = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color background = BackColor;
            if (background.A == 0 && Parent != null)
            {
                background = Parent.BackColor;
            }
            if (background.A == 0)
            {
                background = Theme.Background;
            }
            using (SolidBrush brush = new SolidBrush(background))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            Invalidate();
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using (SolidBrush background = new SolidBrush(BackColor))
            {
                graphics.FillRectangle(background, ClientRectangle);
            }

            RectangleF rect = new RectangleF(0f, 0f, Width, Height);
            Color fill = Color.Transparent;
            Color fore = ForeColor;

            if (!Enabled)
            {
                fill = Theme.SurfaceMuted;
                fore = Theme.TextFaint;
            }
            else if (accent)
            {
                Color baseColor = toggled ? Theme.Break : Theme.Focus;
                if (Pressed)
                {
                    fill = Draw.Mix(baseColor, Color.Black, 0.16);
                }
                else if (Hover)
                {
                    fill = Draw.Mix(baseColor, Color.White, 0.08);
                }
                else
                {
                    fill = baseColor;
                }
                fore = Color.White;
            }
            else if (subtle)
            {
                if (Pressed)
                {
                    fill = Draw.Mix(Theme.SurfaceMuted, Color.Black, 0.08);
                }
                else if (Hover)
                {
                    fill = Theme.SurfaceHover;
                }
                else
                {
                    fill = Theme.SurfaceMuted;
                }
                fore = Theme.Text;
            }
            else if (ghost)
            {
                if (Pressed)
                {
                    fill = Theme.SurfaceHover;
                }
                else if (Hover)
                {
                    fill = Theme.SurfaceMuted;
                }
                fore = toggled ? Theme.Focus : Theme.TextMuted;
            }
            else
            {
                if (Pressed)
                {
                    fill = Theme.SurfaceHover;
                }
                else if (Hover)
                {
                    fill = Theme.SurfaceMuted;
                }
                fore = Theme.Text;
            }

            if (fill.A > 0)
            {
                Draw.FillRounded(graphics, rect, cornerRadius, fill);
            }

            if (Focused && ShowFocusCues)
            {
                using (Pen pen = new Pen(Draw.Mix(fore, Color.White, 0.45), 1f))
                {
                    pen.DashStyle = DashStyle.Dot;
                    Draw.DrawRoundedBorder(
                        graphics,
                        new RectangleF(2f, 2f, Width - 4f, Height - 4f),
                        Math.Max(4f, cornerRadius - 2f),
                        pen.Color,
                        1f);
                }
            }

            DrawContent(graphics, rect, fore);
        }

        private void DrawContent(Graphics graphics, RectangleF rect, Color fore)
        {
            float glyphSize = Math.Min(16f, Math.Max(10f, Height - 16f));
            string text = Text == null ? string.Empty : Text;

            if (text.Length == 0)
            {
                if (glyph != ButtonGlyph.None)
                {
                    RectangleF glyphRect = new RectangleF(
                        (Width - glyphSize) / 2f,
                        (Height - glyphSize) / 2f,
                        glyphSize,
                        glyphSize);
                    DrawGlyph(graphics, glyph, glyphRect, fore);
                }
                return;
            }

            Size textSize = TextRenderer.MeasureText(
                text,
                Font,
                new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPadding);
            float gap = glyph == ButtonGlyph.None ? 0f : 7f;
            float total = glyphSize + gap + textSize.Width;
            float startX = (Width - total) / 2f;

            if (glyph != ButtonGlyph.None)
            {
                RectangleF glyphRect = new RectangleF(
                    startX,
                    (Height - glyphSize) / 2f,
                    glyphSize,
                    glyphSize);
                DrawGlyph(graphics, glyph, glyphRect, fore);
            }

            Rectangle textRect = new Rectangle(
                (int)(startX + glyphSize + gap),
                0,
                (int)(textSize.Width + 2),
                Height);
            TextRenderer.DrawText(
                graphics,
                text,
                Font,
                textRect,
                fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void DrawGlyph(Graphics graphics, ButtonGlyph kind, RectangleF box, Color color)
        {
            float x = box.X;
            float y = box.Y;
            float w = box.Width;
            float h = box.Height;

            using (Pen pen = new Pen(color, Math.Max(1.5f, w * 0.12f)))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                if (kind == ButtonGlyph.Play)
                {
                    using (SolidBrush brush = new SolidBrush(color))
                    {
                        PointF[] triangle = new PointF[]
                        {
                            new PointF(x + w * 0.24f, y + h * 0.13f),
                            new PointF(x + w * 0.24f, y + h * 0.87f),
                            new PointF(x + w * 0.86f, y + h * 0.5f)
                        };
                        graphics.FillPolygon(brush, triangle);
                    }
                }
                else if (kind == ButtonGlyph.Pause)
                {
                    using (SolidBrush brush = new SolidBrush(color))
                    {
                        Draw.FillRounded(graphics, new RectangleF(x + w * 0.22f, y + h * 0.14f, w * 0.22f, h * 0.72f), w * 0.08f, color);
                        Draw.FillRounded(graphics, new RectangleF(x + w * 0.56f, y + h * 0.14f, w * 0.22f, h * 0.72f), w * 0.08f, color);
                    }
                }
                else if (kind == ButtonGlyph.Reset)
                {
                    graphics.DrawArc(pen, x + w * 0.16f, y + h * 0.16f, w * 0.68f, h * 0.68f, 35f, 300f);
                    PointF tip = new PointF(x + w * 0.16f + w * 0.68f * 0.5f, y + h * 0.16f);
                    graphics.DrawLine(pen, tip.X, tip.Y, tip.X - w * 0.14f, tip.Y + h * 0.08f);
                    graphics.DrawLine(pen, tip.X, tip.Y, tip.X + w * 0.02f, tip.Y - h * 0.16f);
                }
                else if (kind == ButtonGlyph.Plus)
                {
                    graphics.DrawLine(pen, x + w * 0.2f, y + h * 0.5f, x + w * 0.8f, y + h * 0.5f);
                    graphics.DrawLine(pen, x + w * 0.5f, y + h * 0.2f, x + w * 0.5f, y + h * 0.8f);
                }
                else if (kind == ButtonGlyph.Minus)
                {
                    graphics.DrawLine(pen, x + w * 0.2f, y + h * 0.5f, x + w * 0.8f, y + h * 0.5f);
                }
                else if (kind == ButtonGlyph.Close)
                {
                    graphics.DrawLine(pen, x + w * 0.26f, y + h * 0.26f, x + w * 0.74f, y + h * 0.74f);
                    graphics.DrawLine(pen, x + w * 0.74f, y + h * 0.26f, x + w * 0.26f, y + h * 0.74f);
                }
                else if (kind == ButtonGlyph.Pin)
                {
                    RectangleF head = new RectangleF(x + w * 0.28f, y + h * 0.12f, w * 0.44f, h * 0.38f);
                    if (toggled)
                    {
                        using (SolidBrush brush = new SolidBrush(color))
                        {
                            graphics.FillEllipse(brush, head);
                        }
                    }
                    else
                    {
                        graphics.DrawEllipse(pen, head);
                    }
                    graphics.DrawLine(pen, x + w * 0.5f, y + h * 0.5f, x + w * 0.5f, y + h * 0.84f);
                    graphics.DrawLine(pen, x + w * 0.32f, y + h * 0.84f, x + w * 0.68f, y + h * 0.84f);
                }
                else if (kind == ButtonGlyph.Volume || kind == ButtonGlyph.VolumeMute)
                {
                    PointF[] speaker = new PointF[]
                    {
                        new PointF(x + w * 0.12f, y + h * 0.38f),
                        new PointF(x + w * 0.32f, y + h * 0.38f),
                        new PointF(x + w * 0.52f, y + h * 0.18f),
                        new PointF(x + w * 0.52f, y + h * 0.82f),
                        new PointF(x + w * 0.32f, y + h * 0.62f),
                        new PointF(x + w * 0.12f, y + h * 0.62f)
                    };
                    graphics.DrawPolygon(pen, speaker);
                    if (kind == ButtonGlyph.Volume)
                    {
                        graphics.DrawArc(pen, x + w * 0.45f, y + h * 0.28f, w * 0.34f, h * 0.44f, -55f, 110f);
                        graphics.DrawArc(pen, x + w * 0.38f, y + h * 0.16f, w * 0.52f, h * 0.68f, -55f, 110f);
                    }
                    else
                    {
                        graphics.DrawLine(pen, x + w * 0.64f, y + h * 0.36f, x + w * 0.88f, y + h * 0.64f);
                        graphics.DrawLine(pen, x + w * 0.88f, y + h * 0.36f, x + w * 0.64f, y + h * 0.64f);
                    }
                }
            }
        }
    }

    internal sealed class TabButton : CustomButton
    {
        private bool selected;
        private Color accentColor = Theme.Focus;

        public TabButton()
        {
            BackColor = Theme.TabBar;
            Font = new Font(Theme.FontFamily, 9.5f, FontStyle.Regular);
        }

        public bool Selected
        {
            get { return selected; }
            set
            {
                if (selected == value)
                {
                    return;
                }
                selected = value;
                Font oldFont = Font;
                Font = new Font(Theme.FontFamily, 9.5f, value ? FontStyle.Bold : FontStyle.Regular);
                if (oldFont != null)
                {
                    oldFont.Dispose();
                }
                Invalidate();
            }
        }

        public Color AccentColor
        {
            get { return accentColor; }
            set { accentColor = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color background = BackColor;
            if (background.A == 0 && Parent != null)
            {
                background = Parent.BackColor;
            }
            if (background.A == 0)
            {
                background = Theme.TabBar;
            }
            using (SolidBrush brush = new SolidBrush(background))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using (SolidBrush background = new SolidBrush(BackColor))
            {
                graphics.FillRectangle(background, ClientRectangle);
            }

            RectangleF rect = new RectangleF(0f, 0f, Width, Height);
            if (selected)
            {
                Draw.FillRounded(graphics, rect, 8f, Theme.Background);
                Draw.DrawRoundedBorder(graphics, new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), 8f, Theme.Border, 1f);
            }
            else if (Hover)
            {
                Draw.FillRounded(graphics, rect, 8f, Theme.SurfaceHover);
            }

            Color fore = selected ? accentColor : Theme.TextMuted;
            TextRenderer.DrawText(
                graphics,
                Text,
                Font,
                ClientRectangle,
                fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            if (Focused && ShowFocusCues)
            {
                using (Pen pen = new Pen(Draw.Mix(fore, Color.White, 0.4), 1f))
                {
                    pen.DashStyle = DashStyle.Dot;
                    Draw.DrawRoundedBorder(graphics, new RectangleF(3f, 3f, Width - 6f, Height - 6f), 6f, pen.Color, 1f);
                }
            }
        }
    }

    internal sealed class ToggleSwitch : Control
    {
        private bool checkedState;
        private bool hover;
        private Color accentColor = Theme.Focus;

        public event EventHandler CheckedChanged;

        public ToggleSwitch()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.Selectable,
                true);
            Size = new Size(38, 22);
            Cursor = Cursors.Hand;
            TabStop = true;
            BackColor = Theme.SurfaceMuted;
        }

        public bool Checked
        {
            get { return checkedState; }
            set
            {
                if (checkedState == value)
                {
                    return;
                }
                checkedState = value;
                Invalidate();
                if (CheckedChanged != null)
                {
                    CheckedChanged(this, EventArgs.Empty);
                }
            }
        }

        public Color AccentColor
        {
            get { return accentColor; }
            set { accentColor = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color background = BackColor;
            if (background.A == 0 && Parent != null)
            {
                background = Parent.BackColor;
            }
            if (background.A == 0)
            {
                background = Theme.SurfaceMuted;
            }
            using (SolidBrush brush = new SolidBrush(background))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnClick(EventArgs e)
        {
            Checked = !Checked;
            base.OnClick(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                Checked = !Checked;
                e.Handled = true;
                return;
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush background = new SolidBrush(BackColor))
            {
                graphics.FillRectangle(background, ClientRectangle);
            }

            Color track = checkedState ? accentColor : Color.FromArgb(209, 213, 219);
            if (hover)
            {
                track = checkedState ? Draw.Mix(accentColor, Color.White, 0.08) : Color.FromArgb(196, 201, 208);
            }
            Draw.FillRounded(graphics, new RectangleF(0f, 0f, Width, Height), Height / 2f, track);

            float knob = Height - 4f;
            float x = checkedState ? Width - knob - 2f : 2f;
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(36, 0, 0, 0)))
            {
                graphics.FillEllipse(shadow, x, 3f, knob, knob);
            }
            using (SolidBrush knobBrush = new SolidBrush(Color.White))
            {
                graphics.FillEllipse(knobBrush, x, 2f, knob, knob);
            }

            if (Focused && ShowFocusCues)
            {
                using (Pen pen = new Pen(Theme.Focus, 1f))
                {
                    pen.DashStyle = DashStyle.Dot;
                    Draw.DrawRoundedBorder(graphics, new RectangleF(1f, 1f, Width - 2f, Height - 2f), Height / 2f, pen.Color, 1f);
                }
            }
        }
    }

    /// <summary>
    /// Compact 简 / 繁 segmented control in the header. Clicking it, or pressing
    /// Space while it holds focus, flips the UI script; the form applies the new
    /// language and persists it.
    /// </summary>
    internal sealed class LanguageSwitch : CustomButton
    {
        private UiLang current = UiLang.Hans;

        public LanguageSwitch()
        {
            Size = new Size(48, 26);
            BackColor = Theme.SurfaceMuted;
            Font = new Font(Theme.FontFamily, 8f, FontStyle.Bold);
            AccessibleName = "Language";
            AccessibleDescription = "Switch between simplified and traditional Chinese";
        }

        public UiLang Current
        {
            get { return current; }
            set
            {
                if (current == value)
                {
                    return;
                }
                current = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using (SolidBrush background = new SolidBrush(BackColor))
            {
                graphics.FillRectangle(background, ClientRectangle);
            }

            Draw.FillRounded(graphics, new RectangleF(0f, 0f, Width, Height), 8f, Theme.SurfaceMuted);

            float segmentWidth = (Width - 4f) / 2f;
            for (int index = 0; index < 2; index++)
            {
                bool active = (index == 0) == (current == UiLang.Hans);
                RectangleF segment = new RectangleF(2f + index * segmentWidth, 2f, segmentWidth, Height - 4f);
                if (active)
                {
                    Draw.FillRounded(graphics, segment, 6f, Theme.Focus);
                }
                else if (Hover)
                {
                    Draw.FillRounded(graphics, segment, 6f, Theme.SurfaceHover);
                }

                string text = index == 0 ? Loc.T("lang.hans") : Loc.T("lang.hant");
                TextRenderer.DrawText(
                    graphics,
                    text,
                    Font,
                    Rectangle.Round(segment),
                    active ? Color.White : Theme.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            if (Focused && ShowFocusCues)
            {
                using (Pen pen = new Pen(Theme.Focus, 1f))
                {
                    pen.DashStyle = DashStyle.Dot;
                    Draw.DrawRoundedBorder(
                        graphics,
                        new RectangleF(1.5f, 1.5f, Width - 3f, Height - 3f),
                        7f,
                        pen.Color,
                        1f);
                }
            }
        }
    }

    internal class RoundedPanel : Panel
    {
        private int radius = 12;
        private Color fillColor = Theme.SurfaceMuted;
        private Color borderColor = Color.Transparent;

        public RoundedPanel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Theme.SurfaceMuted;
        }

        public int Radius
        {
            get { return radius; }
            set
            {
                radius = value;
                UpdateRegion();
                Invalidate();
            }
        }

        public Color FillColor
        {
            get { return fillColor; }
            set { fillColor = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; Invalidate(); }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(BackColor))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush background = new SolidBrush(BackColor))
            {
                e.Graphics.FillRectangle(background, ClientRectangle);
            }
            RectangleF rect = new RectangleF(0f, 0f, Width, Height);
            if (fillColor.A > 0)
            {
                Draw.FillRounded(e.Graphics, rect, radius, fillColor);
            }
            if (borderColor.A > 0)
            {
                Draw.DrawRoundedBorder(e.Graphics, new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), radius, borderColor, 1f);
            }
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0)
            {
                return;
            }
            using (GraphicsPath path = Draw.RoundedRect(new RectangleF(0f, 0f, Width, Height), radius))
            {
                Region previous = Region;
                Region = new Region(path);
                if (previous != null)
                {
                    previous.Dispose();
                }
            }
        }
    }

    internal sealed class TomatoPanel : Control
    {
        public TomatoPanel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Theme.Background;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(BackColor))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush background = new SolidBrush(BackColor))
            {
                e.Graphics.FillRectangle(background, ClientRectangle);
            }
            TomatoRenderer.Draw(e.Graphics, new RectangleF(0f, 0f, Width, Height));
        }
    }

    internal sealed class RingPanel : Control
    {
        private double progress = 1.0;
        private string timeText = "25:00";
        private string phaseText = "专注 · 准备开始";
        private Color accent = Theme.Focus;

        public RingPanel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Theme.Background;
        }

        public double Progress
        {
            get { return progress; }
            set { progress = value; Invalidate(); }
        }

        public string TimeText
        {
            get { return timeText; }
            set { timeText = value; Invalidate(); }
        }

        public string PhaseText
        {
            get { return phaseText; }
            set { phaseText = value; Invalidate(); }
        }

        public Color Accent
        {
            get { return accent; }
            set { accent = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(BackColor))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using (SolidBrush background = new SolidBrush(BackColor))
            {
                graphics.FillRectangle(background, ClientRectangle);
            }

            float size = Math.Min(Width, Height);
            if (size <= 0f)
            {
                return;
            }
            float thickness = Math.Max(7f, size * 0.055f);
            float margin = thickness / 2f + 2f;
            RectangleF ring = new RectangleF(
                (Width - size) / 2f + margin,
                (Height - size) / 2f + margin,
                size - margin * 2f,
                size - margin * 2f);

            using (Pen track = new Pen(Theme.Track, thickness))
            {
                graphics.DrawEllipse(track, ring);
            }

            double value = progress;
            if (value < 0.0)
            {
                value = 0.0;
            }
            if (value > 1.0)
            {
                value = 1.0;
            }
            if (value > 0.001)
            {
                using (Pen pen = new Pen(accent, thickness))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    if (value >= 0.999)
                    {
                        graphics.DrawEllipse(pen, ring);
                    }
                    else
                    {
                        graphics.DrawArc(pen, ring, -90f, (float)(360.0 * value));
                    }
                }
            }

            float timeSize = Math.Max(24f, size * 0.19f);
            using (Font timeFont = new Font(Theme.MonoFontFamily, timeSize, FontStyle.Bold, GraphicsUnit.Pixel))
            using (StringFormat centered = new StringFormat())
            {
                centered.Alignment = StringAlignment.Center;
                centered.LineAlignment = StringAlignment.Center;
                RectangleF timeRect = new RectangleF(0f, Height / 2f - timeSize * 0.95f, Width, timeSize * 1.2f);
                using (SolidBrush brush = new SolidBrush(Theme.Text))
                {
                    graphics.DrawString(timeText, timeFont, brush, timeRect, centered);
                }
            }

            float phaseSize = Math.Max(11f, size * 0.075f);
            using (Font phaseFont = new Font(Theme.FontFamily, phaseSize, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                SizeF phaseMeasure = graphics.MeasureString(phaseText, phaseFont);
                float dot = 5f;
                float gap = 5f;
                float totalWidth = dot + gap + phaseMeasure.Width;
                float startX = (Width - totalWidth) / 2f;
                float phaseTop = Height / 2f + timeSize * 0.42f;

                using (SolidBrush dotBrush = new SolidBrush(accent))
                {
                    graphics.FillEllipse(dotBrush, startX, phaseTop + phaseFont.Height / 2f - dot / 2f, dot, dot);
                }
                using (SolidBrush textBrush = new SolidBrush(Theme.TextMuted))
                {
                    graphics.DrawString(
                        phaseText,
                        phaseFont,
                        textBrush,
                        new RectangleF(startX + dot + gap, phaseTop, phaseMeasure.Width + 4f, phaseFont.Height + 4f));
                }
            }
        }
    }

    internal sealed class PopupForm : Form
    {
        private readonly bool finishedFocus;
        private readonly int minutes;
        private readonly Action onStartNext;
        private readonly Action onLater;
        private readonly bool playSound;
        private Timer fadeTimer;
        private double opacityValue;
        private Panel accentStrip;
        private Label titleLabel;
        private Label messageLabel;
        private ModernButton primaryButton;
        private ModernButton secondaryButton;

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint flags);

        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOACTIVATE = 0x0010;

        public PopupForm(bool finishedFocus, int minutes, Action onStartNext, Action onLater, bool playSound)
        {
            this.finishedFocus = finishedFocus;
            this.minutes = minutes;
            this.onStartNext = onStartNext;
            this.onLater = onLater;
            this.playSound = playSound;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            BackColor = Theme.Background;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            ClientSize = new Size(400, 250);
            Font = new Font(Theme.FontFamily, 9f);
            DoubleBuffered = true;
            KeyPreview = true;
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            BuildUi();
            UpdateWindowRegion();
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x00020000;
                return cp;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            PositionOnScreen();
            Opacity = 0.0;
            fadeTimer = new Timer();
            fadeTimer.Interval = 15;
            fadeTimer.Tick += FadeTick;
            fadeTimer.Start();
            SetTopMost();
            if (playSound)
            {
                Chime.Play();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (fadeTimer != null)
            {
                fadeTimer.Stop();
                fadeTimer.Dispose();
                fadeTimer = null;
            }
            base.OnFormClosed(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Dismiss();
                e.Handled = true;
                return;
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(Theme.Background))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush background = new SolidBrush(Theme.Background))
            {
                e.Graphics.FillRectangle(background, ClientRectangle);
            }
            float radius = Math.Max(14f, Width / 400f * 18f);
            Draw.DrawRoundedBorder(
                e.Graphics,
                new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f),
                radius,
                Theme.Border,
                1f);
        }

        private void BuildUi()
        {
            accentStrip = new Panel();
            accentStrip.Location = new Point(0, 0);
            accentStrip.Size = new Size(400, 5);
            accentStrip.BackColor = finishedFocus ? Theme.Focus : Theme.Break;

            TomatoPanel icon = new TomatoPanel();
            icon.Location = new Point(24, 30);
            icon.Size = new Size(64, 64);
            icon.BackColor = Theme.Background;

            titleLabel = MakeLabel(
                Loc.T(finishedFocus ? "popup.focusTitle" : "popup.breakTitle"),
                104,
                30,
                272,
                28,
                15.5f,
                FontStyle.Bold,
                Theme.Text);
            messageLabel = MakeLabel(
                Loc.F(finishedFocus ? "popup.focusBody" : "popup.breakBody", minutes),
                104,
                60,
                272,
                46,
                9.5f,
                FontStyle.Regular,
                Theme.TextMuted);

            Label hint = MakeLabel(
                Loc.T("popup.hint"),
                24,
                112,
                352,
                18,
                8f,
                FontStyle.Regular,
                Theme.TextFaint);

            primaryButton = new ModernButton();
            primaryButton.Text = Loc.T(finishedFocus ? "btn.startBreak" : "btn.startFocus");
            primaryButton.Location = new Point(24, 140);
            primaryButton.Size = new Size(352, 44);
            primaryButton.Accent = true;
            primaryButton.Toggled = !finishedFocus;
            primaryButton.Glyph = ButtonGlyph.Play;
            primaryButton.CornerRadius = 11;
            primaryButton.Font = new Font(Theme.FontFamily, 10f, FontStyle.Bold);
            primaryButton.BackColor = Theme.Background;
            primaryButton.Click += delegate
            {
                Close();
                if (onStartNext != null)
                {
                    onStartNext();
                }
            };

            secondaryButton = new ModernButton();
            secondaryButton.Text = Loc.T("popup.later");
            secondaryButton.Location = new Point(24, 192);
            secondaryButton.Size = new Size(352, 32);
            secondaryButton.Ghost = true;
            secondaryButton.CornerRadius = 9;
            secondaryButton.Font = new Font(Theme.FontFamily, 9f, FontStyle.Regular);
            secondaryButton.BackColor = Theme.Background;
            secondaryButton.Click += delegate
            {
                Dismiss();
            };

            Controls.Add(accentStrip);
            Controls.Add(icon);
            Controls.Add(titleLabel);
            Controls.Add(messageLabel);
            Controls.Add(hint);
            Controls.Add(primaryButton);
            Controls.Add(secondaryButton);
        }

        private Label MakeLabel(
            string text,
            int x,
            int y,
            int width,
            int height,
            float size,
            FontStyle style,
            Color color)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.Size = new Size(width, height);
            label.AutoSize = false;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Font = new Font(Theme.FontFamily, size, style);
            label.ForeColor = color;
            label.BackColor = Theme.Background;
            return label;
        }

        private void PositionOnScreen()
        {
            Screen screen = Screen.FromPoint(Cursor.Position);
            Rectangle area = screen.WorkingArea;
            int x = area.Left + (area.Width - Width) / 2;
            int y = area.Top + (area.Height - Height) / 2 - 24;
            if (x < area.Left)
            {
                x = area.Left;
            }
            if (y < area.Top)
            {
                y = area.Top;
            }
            Location = new Point(x, y);
        }

        private void FadeTick(object sender, EventArgs e)
        {
            opacityValue += 0.09;
            if (opacityValue >= 1.0)
            {
                opacityValue = 1.0;
                if (fadeTimer != null)
                {
                    fadeTimer.Stop();
                }
            }
            Opacity = opacityValue;
        }

        private void Dismiss()
        {
            Close();
            if (onLater != null)
            {
                onLater();
            }
        }

        private void SetTopMost()
        {
            if (Handle != IntPtr.Zero)
            {
                SetWindowPos(Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
            }
        }

        private void UpdateWindowRegion()
        {
            if (Width <= 0 || Height <= 0)
            {
                return;
            }
            float radius = Math.Max(14f, Width / 400f * 18f);
            using (GraphicsPath path = Draw.RoundedRect(new RectangleF(0f, 0f, Width, Height), radius))
            {
                Region previous = Region;
                Region = new Region(path);
                if (previous != null)
                {
                    previous.Dispose();
                }
            }
        }
    }

    internal sealed class TimerForm : Form
    {
        private readonly AppSettings settings;
        private readonly PomodoroEngine engine;
        private readonly Timer uiTimer;
        private readonly Timer positionTimer;
        private readonly ToolTip toolTip;
        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private ToolStripMenuItem trayShow;
        private ToolStripMenuItem trayToggle;
        private ToolStripMenuItem trayReset;
        private ToolStripMenuItem trayStartup;
        private ToolStripMenuItem trayExit;
        private PopupForm currentPopup;
        private bool reallyExit;
        private bool balloonShown;
        private bool loading = true;
        private bool topMost;
        private bool tabTipLocked;
        private Panel accentStrip;
        private ModernButton pinButton;
        private ModernButton closeButton;
        private LanguageSwitch langSwitch;
        private Label titleLabel;
        private Label subtitleLabel;
        private TabButton focusTab;
        private TabButton breakTab;
        private RingPanel ring;
        private ModernButton primaryButton;
        private ModernButton resetButton;
        private Label focusLabel;
        private Label breakLabel;
        private Label soundLabel;
        private Label focusUnit;
        private Label breakUnit;
        private Label hintLabel;
        private Timer hintFlashTimer;
        private TextBox focusInput;
        private TextBox breakInput;
        private ToggleSwitch soundToggle;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int message, int wParam, int lParam);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint flags);

        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        public TimerForm()
        {
            settings = SettingsStore.Load();
            topMost = settings.TopMost;
            Loc.Set(settings.Language);
            engine = new PomodoroEngine(settings.FocusMinutes, settings.BreakMinutes);
            engine.PhaseCompleted = OnPhaseCompleted;

            toolTip = new ToolTip();
            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 350;
            toolTip.ReshowDelay = 100;

            hintFlashTimer = new Timer();
            hintFlashTimer.Interval = 2600;
            hintFlashTimer.Tick += HintFlashTick;

            BuildUi();
            BuildTray();
            ApplySettings();
            ApplyLanguage();
            UpdateUi();

            uiTimer = new Timer();
            uiTimer.Interval = 250;
            uiTimer.Tick += UiTimerTick;
            uiTimer.Start();

            positionTimer = new Timer();
            positionTimer.Interval = 700;
            positionTimer.Tick += PositionTimerTick;

            Load += TimerFormLoad;
            Move += TimerFormMove;
            FormClosing += TimerFormClosing;
            KeyPreview = true;
        }

        public void ShowFromTray()
        {
            if (IsDisposed)
            {
                return;
            }
            Show();
            if (WindowState == FormWindowState.Minimized)
            {
                WindowState = FormWindowState.Normal;
            }
            Activate();
            BringToFront();
            if (topMost)
            {
                SetTopMost();
            }
        }

        private void BuildUi()
        {
            SuspendLayout();

            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = topMost;
            BackColor = Theme.Background;
            ClientSize = new Size(340, 522);
            Font = new Font(Theme.FontFamily, 9f);
            DoubleBuffered = true;
            KeyPreview = true;
            Text = Loc.T("app.title");
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            Panel header = new Panel();
            header.Location = new Point(0, 0);
            header.Size = new Size(340, 52);
            header.BackColor = Theme.Background;
            header.MouseDown += DragWindow;

            TomatoPanel headerIcon = new TomatoPanel();
            headerIcon.Location = new Point(16, 12);
            headerIcon.Size = new Size(28, 28);
            headerIcon.BackColor = Theme.Background;
            headerIcon.MouseDown += DragWindow;

            titleLabel = MakeLabel(Loc.T("app.title"), 50, 9, 150, 21, 11.5f, FontStyle.Bold, Theme.Text, Theme.Background);
            titleLabel.MouseDown += DragWindow;
            subtitleLabel = MakeLabel(Loc.T("app.subtitle"), 50, 28, 150, 16, 8f, FontStyle.Regular, Theme.TextMuted, Theme.Background);
            subtitleLabel.MouseDown += DragWindow;

            langSwitch = new LanguageSwitch();
            langSwitch.Current = settings.Language;
            langSwitch.Location = new Point(204, 13);
            langSwitch.Size = new Size(48, 26);
            langSwitch.BackColor = Theme.Background;
            langSwitch.Click += delegate { ToggleLanguage(); };

            pinButton = new ModernButton();
            pinButton.Text = string.Empty;
            pinButton.Glyph = ButtonGlyph.Pin;
            pinButton.Ghost = true;
            pinButton.Toggled = topMost;
            pinButton.Location = new Point(258, 12);
            pinButton.Size = new Size(28, 28);
            pinButton.CornerRadius = 8;
            pinButton.BackColor = Theme.Background;
            pinButton.Click += delegate { ToggleTopMost(); };

            closeButton = new ModernButton();
            closeButton.Text = string.Empty;
            closeButton.Glyph = ButtonGlyph.Close;
            closeButton.Ghost = true;
            closeButton.Location = new Point(292, 12);
            closeButton.Size = new Size(28, 28);
            closeButton.CornerRadius = 8;
            closeButton.BackColor = Theme.Background;
            closeButton.Click += delegate { HideToTray(); };

            header.Controls.Add(headerIcon);
            header.Controls.Add(titleLabel);
            header.Controls.Add(subtitleLabel);
            header.Controls.Add(langSwitch);
            header.Controls.Add(pinButton);
            header.Controls.Add(closeButton);

            RoundedPanel tabBar = new RoundedPanel();
            tabBar.Location = new Point(18, 64);
            tabBar.Size = new Size(304, 32);
            tabBar.Radius = 9;
            tabBar.FillColor = Theme.TabBar;
            tabBar.BorderColor = Color.Transparent;
            tabBar.BackColor = Theme.TabBar;

            focusTab = new TabButton();
            focusTab.Text = Loc.T("tab.focus");
            focusTab.Location = new Point(2, 2);
            focusTab.Size = new Size(148, 28);
            focusTab.AccentColor = Theme.Focus;
            focusTab.BackColor = Theme.TabBar;
            focusTab.Click += delegate { SwitchMode(PomodoroMode.Focus); };

            breakTab = new TabButton();
            breakTab.Text = Loc.T("tab.break");
            breakTab.Location = new Point(154, 2);
            breakTab.Size = new Size(148, 28);
            breakTab.AccentColor = Theme.Break;
            breakTab.BackColor = Theme.TabBar;
            breakTab.Click += delegate { SwitchMode(PomodoroMode.Break); };

            tabBar.Controls.Add(focusTab);
            tabBar.Controls.Add(breakTab);

            ring = new RingPanel();
            ring.Location = new Point(90, 108);
            ring.Size = new Size(160, 160);
            ring.BackColor = Theme.Background;

            primaryButton = new ModernButton();
            primaryButton.Text = Loc.T("btn.startFocus");
            primaryButton.Location = new Point(18, 280);
            primaryButton.Size = new Size(254, 42);
            primaryButton.Accent = true;
            primaryButton.Glyph = ButtonGlyph.Play;
            primaryButton.CornerRadius = 10;
            primaryButton.Font = new Font(Theme.FontFamily, 10f, FontStyle.Bold);
            primaryButton.BackColor = Theme.Background;
            primaryButton.Click += delegate { ToggleTimer(); };

            resetButton = new ModernButton();
            resetButton.Text = string.Empty;
            resetButton.Glyph = ButtonGlyph.Reset;
            resetButton.Subtle = true;
            resetButton.Location = new Point(280, 280);
            resetButton.Size = new Size(42, 42);
            resetButton.CornerRadius = 10;
            resetButton.BackColor = Theme.Background;
            resetButton.Click += delegate { ResetTimer(); };

            RoundedPanel settingsCard = new RoundedPanel();
            settingsCard.Location = new Point(18, 334);
            settingsCard.Size = new Size(304, 116);
            settingsCard.Radius = 12;
            settingsCard.FillColor = Theme.SurfaceMuted;
            settingsCard.BorderColor = Color.Transparent;
            settingsCard.BackColor = Theme.SurfaceMuted;

            focusLabel = MakeLabel(Loc.T("label.focusLength"), 12, 12, 120, 24, 9f, FontStyle.Regular, Theme.TextMuted, Theme.SurfaceMuted);
            breakLabel = MakeLabel(Loc.T("label.breakLength"), 12, 46, 120, 24, 9f, FontStyle.Regular, Theme.TextMuted, Theme.SurfaceMuted);
            soundLabel = MakeLabel(Loc.T("label.sound"), 12, 80, 120, 24, 9f, FontStyle.Regular, Theme.TextMuted, Theme.SurfaceMuted);

            focusInput = MakeNumberInput(settings.FocusMinutes, 172, 10, 44, 24);
            breakInput = MakeNumberInput(settings.BreakMinutes, 172, 44, 44, 24);

            ModernButton focusMinus = MakeStepper(ButtonGlyph.Minus, 146, 10);
            ModernButton focusPlus = MakeStepper(ButtonGlyph.Plus, 260, 10);
            ModernButton breakMinus = MakeStepper(ButtonGlyph.Minus, 146, 44);
            ModernButton breakPlus = MakeStepper(ButtonGlyph.Plus, 260, 44);
            focusMinus.Click += delegate { AdjustNumber(focusInput, -1, 1, 180); };
            focusPlus.Click += delegate { AdjustNumber(focusInput, 1, 1, 180); };
            breakMinus.Click += delegate { AdjustNumber(breakInput, -1, 1, 60); };
            breakPlus.Click += delegate { AdjustNumber(breakInput, 1, 1, 60); };

            focusUnit = MakeLabel(Loc.T("unit.minutes"), 218, 10, 40, 24, 8.5f, FontStyle.Regular, Theme.TextFaint, Theme.SurfaceMuted);
            breakUnit = MakeLabel(Loc.T("unit.minutes"), 218, 44, 40, 24, 8.5f, FontStyle.Regular, Theme.TextFaint, Theme.SurfaceMuted);

            soundToggle = new ToggleSwitch();
            soundToggle.Location = new Point(250, 81);
            soundToggle.Size = new Size(38, 22);
            soundToggle.AccentColor = Theme.Focus;
            soundToggle.BackColor = Theme.SurfaceMuted;
            soundToggle.CheckedChanged += SoundToggleChanged;

            settingsCard.Controls.Add(focusLabel);
            settingsCard.Controls.Add(breakLabel);
            settingsCard.Controls.Add(soundLabel);
            settingsCard.Controls.Add(focusInput);
            settingsCard.Controls.Add(breakInput);
            settingsCard.Controls.Add(focusMinus);
            settingsCard.Controls.Add(focusPlus);
            settingsCard.Controls.Add(breakMinus);
            settingsCard.Controls.Add(breakPlus);
            settingsCard.Controls.Add(focusUnit);
            settingsCard.Controls.Add(breakUnit);
            settingsCard.Controls.Add(soundToggle);

            hintLabel = MakeLabel(
                Loc.T("hint.main"),
                18,
                460,
                304,
                42,
                8f,
                FontStyle.Regular,
                Theme.TextFaint,
                Theme.Background);

            accentStrip = new Panel();
            accentStrip.Location = new Point(0, 0);
            accentStrip.Size = new Size(340, 3);
            accentStrip.BackColor = Theme.Focus;

            Controls.Add(header);
            Controls.Add(tabBar);
            Controls.Add(ring);
            Controls.Add(primaryButton);
            Controls.Add(resetButton);
            Controls.Add(settingsCard);
            Controls.Add(hintLabel);
            Controls.Add(accentStrip);
            accentStrip.BringToFront();

            UpdateTooltips();

            ResumeLayout(false);
            PerformLayout();
            UpdateWindowRegion();
        }

        private TextBox MakeNumberInput(int value, int x, int y, int width, int height)
        {
            TextBox input = new TextBox();
            input.Text = value.ToString();
            input.Location = new Point(x, y);
            input.Size = new Size(width, height);
            input.BorderStyle = BorderStyle.None;
            input.TextAlign = HorizontalAlignment.Center;
            input.Font = new Font(Theme.FontFamily, 9.5f, FontStyle.Bold);
            input.BackColor = Theme.SurfaceMuted;
            input.ForeColor = Theme.Text;
            input.MaxLength = 3;
            input.TextChanged += DurationTextChanged;
            input.Leave += DurationLeave;
            input.KeyPress += NumberKeyPress;
            return input;
        }

        private ModernButton MakeStepper(ButtonGlyph glyph, int x, int y)
        {
            ModernButton button = new ModernButton();
            button.Text = string.Empty;
            button.Glyph = glyph;
            button.Subtle = true;
            button.Location = new Point(x, y);
            button.Size = new Size(24, 24);
            button.CornerRadius = 6;
            button.BackColor = Theme.SurfaceMuted;
            button.Font = new Font(Theme.FontFamily, 8f, FontStyle.Regular);
            return button;
        }

        private Label MakeLabel(
            string text,
            int x,
            int y,
            int width,
            int height,
            float size,
            FontStyle style,
            Color color,
            Color background)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.Size = new Size(width, height);
            label.AutoSize = false;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Font = new Font(Theme.FontFamily, size, style);
            label.ForeColor = color;
            label.BackColor = background;
            return label;
        }

        private void BuildTray()
        {
            Icon icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            if (icon == null)
            {
                icon = SystemIcons.Application;
            }

            trayMenu = new ContextMenuStrip();
            trayMenu.Font = new Font(Theme.FontFamily, 9f);

            trayShow = new ToolStripMenuItem(Loc.T("tray.show"));
            trayShow.Font = new Font(trayMenu.Font, FontStyle.Bold);
            trayShow.Click += delegate { ShowFromTray(); };

            trayToggle = new ToolStripMenuItem(Loc.T("tray.start"));
            trayToggle.Click += delegate { ToggleTimer(); };

            trayReset = new ToolStripMenuItem(Loc.T("tray.reset"));
            trayReset.Click += delegate { ResetTimer(); };

            trayStartup = new ToolStripMenuItem(Loc.T("tray.startup"));
            trayStartup.CheckOnClick = false;
            trayStartup.Checked = StartupManager.IsEnabled();
            trayStartup.Click += delegate
            {
                bool next = !StartupManager.IsEnabled();
                StartupManager.SetEnabled(next);
                trayStartup.Checked = next;
            };

            trayExit = new ToolStripMenuItem(Loc.T("tray.exit"));
            trayExit.Click += delegate { ExitApp(); };

            trayMenu.Items.Add(trayShow);
            trayMenu.Items.Add(trayToggle);
            trayMenu.Items.Add(trayReset);
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add(trayStartup);
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add(trayExit);

            trayIcon = new NotifyIcon();
            trayIcon.Icon = icon;
            trayIcon.Text = Loc.T("app.title");
            trayIcon.ContextMenuStrip = trayMenu;
            trayIcon.Visible = true;
            trayIcon.DoubleClick += delegate { ShowFromTray(); };
            trayIcon.BalloonTipClicked += delegate { ShowFromTray(); };
        }

        private void ApplySettings()
        {
            loading = true;
            focusInput.Text = Math.Max(1, Math.Min(180, settings.FocusMinutes)).ToString();
            breakInput.Text = Math.Max(1, Math.Min(60, settings.BreakMinutes)).ToString();
            soundToggle.Checked = settings.SoundEnabled;
            topMost = settings.TopMost;
            TopMost = topMost;
            pinButton.Toggled = topMost;
            pinButton.Invalidate();
            loading = false;
        }

        /// <summary>Applies the active script to every visible surface of the app.</summary>
        private void ApplyLanguage()
        {
            Loc.Set(settings.Language);

            Text = Loc.T("app.title");
            titleLabel.Text = Loc.T("app.title");
            subtitleLabel.Text = Loc.T("app.subtitle");

            focusTab.Text = Loc.T("tab.focus");
            breakTab.Text = Loc.T("tab.break");

            focusLabel.Text = Loc.T("label.focusLength");
            breakLabel.Text = Loc.T("label.breakLength");
            soundLabel.Text = Loc.T("label.sound");
            focusUnit.Text = Loc.T("unit.minutes");
            breakUnit.Text = Loc.T("unit.minutes");

            hintLabel.Text = Loc.T("hint.main");
            hintLabel.ForeColor = Theme.TextFaint;
            hintFlashTimer.Stop();

            langSwitch.Current = settings.Language;
            UpdateTooltips();
            ApplyTrayLanguage();
            UpdateUi();
        }

        private void ApplyTrayLanguage()
        {
            if (trayShow != null)
            {
                trayShow.Text = Loc.T("tray.show");
            }
            if (trayReset != null)
            {
                trayReset.Text = Loc.T("tray.reset");
            }
            if (trayStartup != null)
            {
                trayStartup.Text = Loc.T("tray.startup");
            }
            if (trayExit != null)
            {
                trayExit.Text = Loc.T("tray.exit");
            }
        }

        private void UpdateTooltips()
        {
            toolTip.SetToolTip(pinButton, topMost ? Loc.T("tip.pinOn") : Loc.T("tip.pinOff"));
            toolTip.SetToolTip(closeButton, Loc.T("tip.hide"));
            toolTip.SetToolTip(resetButton, Loc.T("tip.reset"));
            toolTip.SetToolTip(langSwitch, settings.Language == UiLang.Hans ? Loc.T("tip.toHant") : Loc.T("tip.toHans"));
        }

        private void ToggleLanguage()
        {
            settings.Language = settings.Language == UiLang.Hans ? UiLang.Hant : UiLang.Hans;
            ApplyLanguage();
            SaveSettings();
        }

        /// <summary>Shows a temporary note in the hint line, then restores the default text.</summary>
        private void FlashHint(string message)
        {
            if (hintLabel == null)
            {
                return;
            }
            hintLabel.Text = message;
            hintLabel.ForeColor = Theme.Focus;
            hintFlashTimer.Stop();
            hintFlashTimer.Start();
        }

        private void HintFlashTick(object sender, EventArgs e)
        {
            hintFlashTimer.Stop();
            if (hintLabel == null)
            {
                return;
            }
            hintLabel.Text = Loc.T("hint.main");
            hintLabel.ForeColor = Theme.TextFaint;
        }

        private void TimerFormLoad(object sender, EventArgs e)
        {
            loading = true;
            bool positioned = false;
            if (settings.WindowX != int.MinValue && settings.WindowY != int.MinValue)
            {
                Rectangle saved = new Rectangle(settings.WindowX, settings.WindowY, Width, Height);
                foreach (Screen screen in Screen.AllScreens)
                {
                    if (screen.WorkingArea.IntersectsWith(saved))
                    {
                        Location = new Point(settings.WindowX, settings.WindowY);
                        positioned = true;
                        break;
                    }
                }
            }
            if (!positioned)
            {
                Rectangle area = Screen.PrimaryScreen.WorkingArea;
                int x = area.Right - Width - 20;
                int y = area.Bottom - Height - 20;
                if (x < area.Left)
                {
                    x = area.Left;
                }
                if (y < area.Top)
                {
                    y = area.Top;
                }
                Location = new Point(x, y);
            }
            loading = false;
            if (topMost)
            {
                SetTopMost();
            }
        }

        private void TimerFormMove(object sender, EventArgs e)
        {
            if (loading)
            {
                return;
            }
            positionTimer.Stop();
            positionTimer.Start();
        }

        private void PositionTimerTick(object sender, EventArgs e)
        {
            positionTimer.Stop();
            SaveSettings();
        }

        private void TimerFormClosing(object sender, FormClosingEventArgs e)
        {
            if (!reallyExit)
            {
                e.Cancel = true;
                HideToTray();
                return;
            }
            SaveSettings();
            if (trayIcon != null)
            {
                trayIcon.Visible = false;
                trayIcon.Dispose();
                trayIcon = null;
            }
        }

        private void UiTimerTick(object sender, EventArgs e)
        {
            engine.Update(DateTime.Now);
            UpdateUi();
        }

        private void OnPhaseCompleted(PhaseCompletedInfo info)
        {
            UpdateUi();
            ShowCompletionPopup(info);
        }

        private void ShowCompletionPopup(PhaseCompletedInfo info)
        {
            if (currentPopup != null && !currentPopup.IsDisposed)
            {
                currentPopup.Close();
            }
            PopupForm popup = new PopupForm(
                info.Finished == PomodoroMode.Focus,
                info.Minutes,
                StartNextFromPopup,
                delegate { },
                settings.SoundEnabled);
            popup.FormClosed += delegate
            {
                if (currentPopup == popup)
                {
                    currentPopup = null;
                }
            };
            currentPopup = popup;
            popup.Show();
        }

        private void StartNextFromPopup()
        {
            engine.StartPause(DateTime.Now);
            UpdateUi();
        }

        private void ToggleTimer()
        {
            engine.StartPause(DateTime.Now);
            UpdateUi();
        }

        private void ResetTimer()
        {
            engine.Reset();
            UpdateUi();
        }

        private void SwitchMode(PomodoroMode mode)
        {
            if (!engine.TrySwitchMode(mode) && engine.State == PomodoroState.Running && engine.Mode != mode)
            {
                FlashHint(Loc.T("hint.locked"));
            }
            UpdateUi();
        }

        private void DurationTextChanged(object sender, EventArgs e)
        {
            if (loading || focusInput == null || breakInput == null)
            {
                return;
            }
            int focus;
            int rest;
            if (!int.TryParse(focusInput.Text, out focus) || !int.TryParse(breakInput.Text, out rest))
            {
                return;
            }
            focus = Math.Max(1, Math.Min(180, focus));
            rest = Math.Max(1, Math.Min(60, rest));
            settings.FocusMinutes = focus;
            settings.BreakMinutes = rest;
            engine.SetDurations(focus, rest);
            UpdateUi();
            SaveSettings();
        }

        private void DurationLeave(object sender, EventArgs e)
        {
            if (focusInput == null || breakInput == null)
            {
                return;
            }
            focusInput.Text = ReadNumber(focusInput, settings.FocusMinutes, 1, 180).ToString();
            breakInput.Text = ReadNumber(breakInput, settings.BreakMinutes, 1, 60).ToString();
        }

        private void NumberKeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private int ReadNumber(TextBox input, int fallback, int min, int max)
        {
            int value;
            if (input == null || !int.TryParse(input.Text, out value))
            {
                return fallback;
            }
            if (value < min)
            {
                return min;
            }
            if (value > max)
            {
                return max;
            }
            return value;
        }

        private void AdjustNumber(TextBox input, int delta, int min, int max)
        {
            int value = ReadNumber(input, min, min, max);
            int next = Math.Max(min, Math.Min(max, value + delta));
            if (next != value)
            {
                input.Text = next.ToString();
            }
        }

        private void SoundToggleChanged(object sender, EventArgs e)
        {
            if (loading)
            {
                return;
            }
            settings.SoundEnabled = soundToggle.Checked;
            SaveSettings();
        }

        private void ToggleTopMost()
        {
            topMost = !topMost;
            settings.TopMost = topMost;
            TopMost = topMost;
            pinButton.Toggled = topMost;
            pinButton.Invalidate();
            toolTip.SetToolTip(pinButton, topMost ? Loc.T("tip.pinOn") : Loc.T("tip.pinOff"));
            if (topMost)
            {
                SetTopMost();
            }
            SaveSettings();
        }

        private void UpdateUi()
        {
            if (engine == null || ring == null)
            {
                return;
            }

            bool focus = engine.Mode == PomodoroMode.Focus;
            Color accent = focus ? Theme.Focus : Theme.Break;
            accentStrip.BackColor = accent;
            ring.Accent = accent;
            ring.Progress = engine.Progress;
            ring.TimeText = engine.TimeText;

            string status = Loc.T("phase.ready");
            if (engine.State == PomodoroState.Running)
            {
                status = Loc.T("phase.running");
            }
            else if (engine.State == PomodoroState.Paused)
            {
                status = Loc.T("phase.paused");
            }
            ring.PhaseText = (focus ? Loc.T("tab.focus") : Loc.T("tab.break")) + " · " + status;

            focusTab.Selected = focus;
            breakTab.Selected = !focus;

            bool locked = engine.State == PomodoroState.Running;
            if (locked != tabTipLocked)
            {
                tabTipLocked = locked;
                string tabTip = locked ? Loc.T("tip.switchLocked") : string.Empty;
                toolTip.SetToolTip(focusTab, tabTip);
                toolTip.SetToolTip(breakTab, tabTip);
            }

            primaryButton.Accent = true;
            primaryButton.Toggled = !focus;
            primaryButton.Glyph = engine.State == PomodoroState.Running ? ButtonGlyph.Pause : ButtonGlyph.Play;
            if (engine.State == PomodoroState.Running)
            {
                primaryButton.Text = Loc.T("btn.pause");
            }
            else if (engine.State == PomodoroState.Paused)
            {
                primaryButton.Text = Loc.T("btn.resume");
            }
            else
            {
                primaryButton.Text = Loc.T(focus ? "btn.startFocus" : "btn.startBreak");
            }

            if (trayToggle != null)
            {
                trayToggle.Text = engine.State == PomodoroState.Running
                    ? Loc.T("tray.pause")
                    : engine.State == PomodoroState.Paused
                        ? Loc.T("tray.resume")
                        : Loc.T("tray.start");
            }
            if (trayIcon != null)
            {
                try
                {
                    trayIcon.Text = Loc.T("app.title") + " · " + (focus ? Loc.T("tab.focus") : Loc.T("tab.break")) + " " + engine.TimeText;
                }
                catch
                {
                }
            }
        }

        private void HideToTray()
        {
            Hide();
            if (!balloonShown && trayIcon != null)
            {
                balloonShown = true;
                try
                {
                    trayIcon.ShowBalloonTip(2500, Loc.T("tray.balloonTitle"), Loc.T("tray.balloonBody"), ToolTipIcon.Info);
                }
                catch
                {
                }
            }
        }

        private void ExitApp()
        {
            reallyExit = true;
            if (trayIcon != null)
            {
                trayIcon.Visible = false;
                trayIcon.Dispose();
                trayIcon = null;
            }
            Close();
            Application.Exit();
        }

        private void SaveSettings()
        {
            if (settings == null)
            {
                return;
            }
            settings.WindowX = Location.X;
            settings.WindowY = Location.Y;
            SettingsStore.Save(settings);
        }

        private void DragWindow(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        private void SetTopMost()
        {
            if (Handle != IntPtr.Zero)
            {
                SetWindowPos(Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateWindowRegion();
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(Theme.Background))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush background = new SolidBrush(Theme.Background))
            {
                e.Graphics.FillRectangle(background, ClientRectangle);
            }
            float radius = Math.Max(14f, Width / 340f * 18f);
            Draw.DrawRoundedBorder(
                e.Graphics,
                new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f),
                radius,
                Theme.Border,
                1f);
        }

        private void UpdateWindowRegion()
        {
            if (Width <= 0 || Height <= 0)
            {
                return;
            }
            float radius = Math.Max(14f, Width / 340f * 18f);
            using (GraphicsPath path = Draw.RoundedRect(new RectangleF(0f, 0f, Width, Height), radius))
            {
                Region previous = Region;
                Region = new Region(path);
                if (previous != null)
                {
                    previous.Dispose();
                }
            }
        }
    }
}

