// Layout helpers shared by the module pages: metrics row, standard table style, and grid corner clipping.

namespace PMS_v1.UserControls
{
    internal static class ModulePageLayout
    {
        // Height of the metrics (stat card) row, same as the Dashboard: 154px row minus 3px margin above and below = 148px cards
        internal const int MetricsRowHeight = 154;

        internal static void ApplyStandardLayout(
            TableLayoutPanel pageLayout,
            Control header,
            TableLayoutPanel metrics,
            Control actions,
            Control content)
        {
            pageLayout.SuspendLayout();
            metrics.SuspendLayout();

            pageLayout.Dock = DockStyle.Fill;
            pageLayout.Padding = Padding.Empty;
            pageLayout.Margin = new Padding(3, 3, 3, 3);
            pageLayout.ColumnCount = 1;
            pageLayout.RowCount = 4;
            pageLayout.ColumnStyles.Clear();
            pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pageLayout.RowStyles.Clear();
            pageLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, MetricsRowHeight));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            header.Dock = DockStyle.Fill;
            header.Margin = new Padding(3, 3, 3, 3);
            LayoutMetricCards(metrics);

            actions.Dock = DockStyle.Fill;
            actions.Margin = new Padding(15, 3, 15, 3);
            content.Dock = DockStyle.Fill;
            content.Margin = new Padding(15, 3, 15, 3);

            metrics.ResumeLayout(true);
            pageLayout.ResumeLayout(true);
        }

        // Lets a page with its own table (the Dashboard) use the same metrics row as the module pages
        internal static void ApplyMetricsRow(TableLayoutPanel pageLayout, int rowIndex, TableLayoutPanel metrics)
        {
            pageLayout.RowStyles[rowIndex] = new RowStyle(SizeType.Absolute, MetricsRowHeight);
            LayoutMetricCards(metrics);
        }

        // Equal-width columns, cards fill their cell, 15px outer / 7px inner gaps (as on the Dashboard)
        private static void LayoutMetricCards(TableLayoutPanel metrics)
        {
            metrics.SuspendLayout();
            metrics.Dock = DockStyle.Fill;
            metrics.Margin = new Padding(3, 3, 3, 3);
            metrics.ColumnCount = metrics.Controls.Count;
            metrics.ColumnStyles.Clear();

            int cardCount = metrics.Controls.Count;
            if (cardCount > 0)
            {
                float columnWidth = 100F / cardCount;
                for (int i = 0; i < cardCount; i++)
                    metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, columnWidth));
            }

            for (int i = 0; i < cardCount; i++)
            {
                Control card = metrics.GetControlFromPosition(i, 0) ?? metrics.Controls[i];
                card.Dock = DockStyle.Fill;
                card.Margin = new Padding(i == 0 ? 15 : 7, 0, i == cardCount - 1 ? 15 : 7, 0);
            }

            metrics.ResumeLayout(true);
        }

        // Standard table look for every page, including the light-blue chosen row (no need to call GridHelper.ShowSelection)
        internal static void ApplyStandardGridStyle(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.EnableHeadersVisualStyles = false;
            grid.RowTemplate.Height = 42;
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(74, 151, 196),
                ForeColor = Color.White,
                Font = new Font("Century Gothic", 9F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                SelectionBackColor = Color.FromArgb(74, 151, 196),
                SelectionForeColor = Color.White
            };
            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(44, 49, 53),
                Font = new Font("Century Gothic", 9F),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 8, 0),
                SelectionBackColor = GridHelper.SelectionBack,   // light blue so the chosen row is visible
                SelectionForeColor = Color.FromArgb(44, 49, 53)
            };
            grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                SelectionBackColor = GridHelper.SelectionBack,   // light blue so the chosen row is visible
                SelectionForeColor = Color.FromArgb(44, 49, 53)
            };
        }

        // For DataGridViews: fills the rounded panel and clips the grid corners so the header follows the curve
        internal static void FitGridToRoundedPanel(RoundedPanel panel, DataGridView grid)
        {
            panel.Padding = Padding.Empty;
            grid.Dock = DockStyle.Fill;

            // Tables that add their columns in code get header text aligned with the cells (the Dashboard defines its columns in the designer, so it is left alone)
            if (grid.Columns.Count == 0)
                grid.ColumnAdded += (_, e) => AlignHeaderWithCells(e.Column);

            void ClipCorners()
            {
                if (grid.Width <= 0 || grid.Height <= 0) return;

                int d = Math.Max(1, panel.BorderRadius * 2);
                d = Math.Min(d, Math.Min(grid.Width, grid.Height));
                using var path = new System.Drawing.Drawing2D.GraphicsPath();
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(grid.Width - d, 0, d, d, 270, 90);
                path.AddArc(grid.Width - d, grid.Height - d, d, d, 0, 90);
                path.AddArc(0, grid.Height - d, d, d, 90, 90);
                path.CloseFigure();

                var old = grid.Region;
                grid.Region = new Region(path);
                old?.Dispose();
            }

            grid.SizeChanged += (_, _) => ClipCorners();
            ClipCorners();
        }

        // Header text uses the same alignment and padding as the cells below it
        private static void AlignHeaderWithCells(DataGridViewColumn column)
        {
            DataGridView? grid = column.DataGridView;
            if (grid == null) return;

            DataGridViewCellStyle own = column.DefaultCellStyle;
            DataGridViewCellStyle body = grid.DefaultCellStyle;

            column.HeaderCell.Style.Alignment = own.Alignment != DataGridViewContentAlignment.NotSet
                ? own.Alignment : body.Alignment;
            column.HeaderCell.Style.Padding = own.Padding != Padding.Empty
                ? own.Padding : body.Padding;
        }
    }
}