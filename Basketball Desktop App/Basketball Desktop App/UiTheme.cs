using System.Drawing;
using System.Windows.Forms;

namespace BasketballDesktopApp
{
    // Colors used in all forms (same values are set in the Designer files):
    //   Dark   (31,41,55)    -> header bars, grid header
    //   Orange (232,99,10)   -> main buttons, accents
    //   Light  (243,244,246) -> page background
    public static class UiTheme
    {
        public static readonly Color Orange = Color.FromArgb(232, 99, 10);
        public static readonly Color Dark = Color.FromArgb(31, 41, 55);
        public static readonly Color Light = Color.FromArgb(243, 244, 246);

        // Gives the players table a clean, simple look.
        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(229, 231, 235);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Dark;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Dark;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            grid.DefaultCellStyle.ForeColor = Dark;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(253, 230, 210);
            grid.DefaultCellStyle.SelectionForeColor = Dark;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(253, 230, 210);
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Dark;
            grid.RowTemplate.Height = 34;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
