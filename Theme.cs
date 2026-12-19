using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Suite;

namespace FirstPCPanel
{
    /// <summary>
    /// Shared design tokens and styling helpers used by the panel forms.
    /// </summary>
    internal static class Theme
    {
        // Palette - Red & Black
        public static readonly Color Background = Color.FromArgb(6, 6, 8);
        public static readonly Color Sidebar = Color.FromArgb(12, 12, 14);
        public static readonly Color Surface = Color.FromArgb(17, 17, 20);
        public static readonly Color SurfaceAlt = Color.FromArgb(24, 24, 28);
        public static readonly Color SurfaceHover = Color.FromArgb(30, 30, 35);
        public static readonly Color Border = Color.FromArgb(38, 38, 44);
        public static readonly Color Accent = Color.FromArgb(229, 57, 53);
        public static readonly Color AccentHover = Color.FromArgb(244, 84, 80);
        public static readonly Color AccentPressed = Color.FromArgb(180, 40, 37);
        public static readonly Color AccentSoft = Color.FromArgb(60, 22, 24);
        public static readonly Color TextPrimary = Color.FromArgb(236, 236, 240);
        public static readonly Color TextSecondary = Color.FromArgb(138, 138, 148);
        public static readonly Color TextMuted = Color.FromArgb(96, 96, 104);
        public static readonly Color Success = Color.FromArgb(76, 175, 80);
        public static readonly Color Warning = Color.FromArgb(255, 193, 7);
        public static readonly Color Error = Color.FromArgb(229, 57, 53);

        // Typography
        public static readonly Font Brand = new Font("Sitka Small", 17F, FontStyle.Bold | FontStyle.Italic);
        public static readonly Font BrandSmall = new Font("Sitka Small", 12F, FontStyle.Bold | FontStyle.Italic);
        public static readonly Font Body = new Font("Segoe UI", 9.5F);
        public static readonly Font Small = new Font("Segoe UI", 8.25F);
        public static readonly Font Caption = new Font("Segoe UI", 8F, FontStyle.Bold);
        public static readonly Font Button = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font Feature = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font Status = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font Glyph = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font Nav = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font PageTitle = new Font("Segoe UI", 13F, FontStyle.Bold);
        public static readonly Font Metric = new Font("Segoe UI", 20F, FontStyle.Bold);
        public static readonly Font Mono = new Font("Consolas", 8.5F);

        public static void StyleTextBox(Guna2TextBox box)
        {
            box.BackColor = Color.Transparent;
            box.FillColor = SurfaceAlt;
            box.BorderColor = Border;
            box.BorderRadius = 8;
            box.ForeColor = TextPrimary;
            box.PlaceholderForeColor = TextSecondary;
            box.FocusedState.BorderColor = Accent;
            box.HoverState.BorderColor = Color.FromArgb(62, 62, 70);
            box.Font = Body;
            box.CustomizableEdges = new CustomizableEdges();
            box.ShadowDecoration.CustomizableEdges = new CustomizableEdges();
        }

        public static void StyleToggle(Guna2ToggleSwitch toggle)
        {
            toggle.Animated = true;
            toggle.CheckedState.BorderColor = Accent;
            toggle.CheckedState.FillColor = Accent;
            toggle.CheckedState.InnerBorderColor = Color.White;
            toggle.CheckedState.InnerColor = Color.White;
            toggle.UncheckedState.BorderColor = Color.FromArgb(70, 70, 80);
            toggle.UncheckedState.FillColor = Color.FromArgb(45, 45, 52);
            toggle.UncheckedState.InnerBorderColor = Color.White;
            toggle.UncheckedState.InnerColor = Color.FromArgb(205, 205, 212);
            toggle.CustomizableEdges = new CustomizableEdges();
            toggle.ShadowDecoration.CustomizableEdges = new CustomizableEdges();
        }

        public static void StylePrimaryButton(Guna2Button button)
        {
            button.BorderRadius = 8;
            button.FillColor = Accent;
            button.ForeColor = Color.White;
            button.Font = Button;
            button.HoverState.FillColor = AccentHover;
            button.PressedColor = AccentPressed;
            button.DisabledState.BorderColor = Color.Transparent;
            button.DisabledState.FillColor = Color.FromArgb(58, 58, 64);
            button.DisabledState.ForeColor = Color.FromArgb(140, 140, 148);
            button.CustomizableEdges = new CustomizableEdges();
            button.ShadowDecoration.CustomizableEdges = new CustomizableEdges();
        }

        public static void StyleSecondaryButton(Guna2Button button)
        {
            button.BorderRadius = 8;
            button.BorderThickness = 1;
            button.BorderColor = Border;
            button.FillColor = SurfaceAlt;
            button.ForeColor = TextPrimary;
            button.Font = Button;
            button.HoverState.FillColor = SurfaceHover;
            button.PressedColor = Color.FromArgb(14, 14, 16);
            button.CustomizableEdges = new CustomizableEdges();
            button.ShadowDecoration.CustomizableEdges = new CustomizableEdges();
        }

        public static void StyleCard(Guna2Panel panel)
        {
            panel.BackColor = Surface;
            panel.BorderColor = Border;
            panel.BorderThickness = 1;
            panel.BorderRadius = 14;
            panel.CustomizableEdges = new CustomizableEdges();
            panel.ShadowDecoration.CustomizableEdges = new CustomizableEdges();
        }

        public static void StyleNavButton(Guna2Button button)
        {
            button.BorderRadius = 8;
            button.FillColor = Color.Transparent;
            button.ForeColor = TextSecondary;
            button.Font = Nav;
            button.TextAlign = HorizontalAlignment.Left;
            button.HoverState.FillColor = SurfaceHover;
            button.HoverState.ForeColor = TextPrimary;
            button.PressedColor = AccentSoft;
            button.CustomizableEdges = new CustomizableEdges();
            button.ShadowDecoration.CustomizableEdges = new CustomizableEdges();
        }

        public static void StyleCloseButton(Guna2Button button)
        {
            button.Animated = true;
            button.Cursor = Cursors.Hand;
            button.BorderRadius = 14;
            button.FillColor = Color.FromArgb(52, 24, 26);
            button.ForeColor = Color.FromArgb(255, 120, 115);
            button.HoverState.FillColor = Accent;
            button.HoverState.ForeColor = Color.White;
            button.PressedColor = AccentPressed;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.CustomizableEdges = new CustomizableEdges();
            button.ShadowDecoration.CustomizableEdges = new CustomizableEdges();
        }
    }
}
