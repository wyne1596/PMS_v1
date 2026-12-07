// Small DataGridView helpers shared by the module pages: row highlight, row filtering, text matching.

namespace PMS_v1.UserControls
{
    public static class GridHelper
    {
        // Light blue for the chosen row (same color as ModulePageLayout.ApplyStandardGridStyle)
        internal static readonly Color SelectionBack = Color.FromArgb(232, 243, 250);

        // Gives a grid the light-blue chosen-row highlight (only needed by grids that style themselves)
        public static void ShowSelection(DataGridView grid)
        {
            grid.DefaultCellStyle.SelectionBackColor = SelectionBack;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = SelectionBack;
        }

        // Shows only the rows that pass 'keep'
        public static void Filter(DataGridView grid, Func<DataGridViewRow, bool> keep)
        {
            // Clear the current cell first: a grid throws if the row holding it is hidden
            grid.CurrentCell = null;
            foreach (DataGridViewRow row in grid.Rows)
                row.Visible = keep(row);
        }

        // True when the cell's text contains 'text' (case-insensitive)
        public static bool Has(DataGridViewRow row, string column, string text) =>
            row.Cells[column].Value?.ToString()?.Contains(text, StringComparison.OrdinalIgnoreCase) == true;
    }
}