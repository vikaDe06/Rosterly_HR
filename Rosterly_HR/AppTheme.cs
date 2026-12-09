using System.Drawing;
using System.Windows.Forms;

namespace Rosterly_HR
{
    // Shared look for every screen. Change a colour here and all screens update.
    public static class AppTheme
    {
        // Colours
        public static readonly Color Sidebar = Color.FromArgb(31, 41, 55);     // #1F2937
        public static readonly Color SidebarHover = Color.FromArgb(55, 65, 81);     // #374151
        public static readonly Color SidebarText = Color.FromArgb(255, 255, 255);  // #FFFFFF
        public static readonly Color SidebarMuted = Color.FromArgb(156, 163, 175);  // #9CA3AF
        public static readonly Color Accent = Color.FromArgb(13, 148, 136);   // #0D9488
        public static readonly Color Selection = Color.FromArgb(204, 251, 241);  // #CCFBF1
        public static readonly Color Background = Color.FromArgb(243, 244, 246);  // #F3F4F6
        public static readonly Color Card = Color.White;                    // #FFFFFF
        public static readonly Color Border = Color.FromArgb(209, 213, 219);  // #D1D5DB
        public static readonly Color TextDark = Color.FromArgb(17, 24, 39);     // #111827
        public static readonly Color TextMuted = Color.FromArgb(107, 114, 128);  // #6B7280
        public static readonly Color Success = Color.FromArgb(22, 163, 74);    // #16A34A
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);    // #DC2626

        // Fonts
        public static readonly Font TitleFont = new Font("Segoe UI Semibold", 16F);
        public static readonly Font BigFont = new Font("Segoe UI Semibold", 22F);
        public static readonly Font ButtonFont = new Font("Segoe UI Semibold", 10F);
        public static readonly Font BodyFont = new Font("Segoe UI", 10F);
        public static readonly Font SmallFont = new Font("Segoe UI", 9F);

        // Filled buttons (outlined = true gives a white button with a border)
        public static void StyleButton(Button button, Color back, Color fore, bool outlined = false)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = outlined ? 1 : 0;
            button.FlatAppearance.BorderColor = Border;
            button.BackColor = back;
            button.ForeColor = fore;
            button.Font = ButtonFont;
            button.Cursor = Cursors.Hand;
        }

        // Sidebar menu buttons
        public static void StyleNavButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = SidebarHover;
            button.BackColor = Sidebar;
            button.ForeColor = SidebarText;
            button.Font = BodyFont;
            button.Padding = new Padding(24, 0, 0, 0);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Cursor = Cursors.Hand;
        }

        // Small grey captions above fields
        public static void StyleCaption(Label label)
        {
            label.Font = SmallFont;
            label.ForeColor = TextMuted;
        }

        public const string DateFormat = "dd/MM/yyyy";

        // Data grids used for lists
        public static void StyleGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Card;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeight = 34;
            grid.EnableHeadersVisualStyles = false;
            grid.Font = BodyFont;
            grid.GridColor = Border;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 32;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Accent;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = ButtonFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Accent;
            grid.DefaultCellStyle.SelectionBackColor = Selection;
            grid.DefaultCellStyle.SelectionForeColor = TextDark;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
        }
    }
}