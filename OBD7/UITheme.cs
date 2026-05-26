using System;
using System.Drawing;
using System.Windows.Forms;

namespace OBD7
{
    public enum ButtonKind
    {
        Primary,   
        Secondary, 
        Success, 
        Danger,    
        Ghost 
    }

    public static class UITheme
    {
        public static Color BgDark = Color.FromArgb(30, 30, 30);
        public static Color BgMid = Color.FromArgb(45, 45, 48);
        public static Color BgSurface = Color.FromArgb(37, 37, 38);

        public static Color TextPrimary = Color.FromArgb(250, 250, 250);
        public static Color TextSecondary = Color.FromArgb(200, 200, 200);

        public static Color BorderColor = Color.FromArgb(80, 80, 85);

        public static Color AccentBlue = Color.FromArgb(0, 122, 204);
        public static Color AccentRed = Color.FromArgb(220, 53, 69);

        public static Font FontHeading = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
        public static Font FontBody = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static Font FontLabel = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static Font FontBtnSmall = new Font("Segoe UI", 10F, FontStyle.Bold);

        public static void Apply(Form form)
        {
            form.BackColor = BgDark;
            form.ForeColor = TextPrimary;
            form.Font = FontBody;

            foreach (Control ctrl in form.Controls)
            {
                ApplyToControlRecursive(ctrl);
            }
        }

        private static void ApplyToControlRecursive(Control ctrl)
        {
            if (ctrl is GroupBox || ctrl is Panel)
            {
                ctrl.BackColor = BgMid;
                ctrl.ForeColor = TextPrimary;
            }
            if (ctrl is TabControl tc) tc.BackColor = BgDark;
            if (ctrl is TabPage tp)
            {
                tp.BackColor = BgDark;
                tp.ForeColor = TextPrimary;
            }
            if (ctrl is TextBox txt)
            {
                txt.BackColor = BgSurface;
                txt.ForeColor = TextPrimary;
                txt.BorderStyle = BorderStyle.FixedSingle;
            }
            if (ctrl is Label lbl)
            {
                lbl.BackColor = Color.Transparent;
                lbl.ForeColor = TextPrimary;
            }
            if (ctrl is DataGridView dgv)
            {
                dgv.EnableHeadersVisualStyles = false;
                dgv.BackgroundColor = BgDark;
                dgv.BorderStyle = BorderStyle.None;
                dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgv.GridColor = BorderColor;
                dgv.RowHeadersVisible = false;
                dgv.AllowUserToResizeRows = false;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = BgMid;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
                dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = BgMid;
                dgv.ColumnHeadersHeight = 40;

                dgv.DefaultCellStyle.BackColor = BgSurface;
                dgv.DefaultCellStyle.ForeColor = TextPrimary;
                dgv.DefaultCellStyle.Font = FontBody;
                dgv.DefaultCellStyle.SelectionBackColor = AccentBlue;
                dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                dgv.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
                dgv.RowTemplate.Height = 35;
            }

            if (ctrl.HasChildren)
            {
                foreach (Control child in ctrl.Controls) ApplyToControlRecursive(child);
            }
        }

        public static void ApplyButtonKind(Button btn, ButtonKind kind)
        {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = FontBtnSmall;
            btn.Cursor = Cursors.Hand;

            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Padding = new Padding(0);

            switch (kind)
            {
                case ButtonKind.Primary:
                case ButtonKind.Success:
                    btn.BackColor = AccentBlue;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(28, 151, 234);
                    break;
                case ButtonKind.Danger:
                    btn.BackColor = AccentRed;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 75, 90);
                    break;
                case ButtonKind.Secondary:
                case ButtonKind.Ghost:
                default:
                    btn.BackColor = Color.FromArgb(85, 85, 90);
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(100, 100, 105);
                    break;
            }
        }

        public static void StyleGrid(DataGridView dgv) => ApplyToControlRecursive(dgv);
        public static void StyleTextBox(TextBox tb) => ApplyToControlRecursive(tb);
        public static void StyleTabControl(TabControl tc) => ApplyToControlRecursive(tc);
    }
}