using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Indy3ShopInvoicing.Models;

namespace SuperShopInvoicer.Forms
{
    internal static class StatusPins
    {
        // A null pin means the color follows the work order status.
        public static string Resolve(WorkOrder order)
        {
            // Convert old saved pin names to one of the four supported names.
            switch (order.StatusPin)
            {
                case "In Progress":
                case "Blue":
                    return "In Progress";
                case "Waiting on Part":
                case "Waiting for Parts":
                case "Yellow":
                    return "Waiting on Part";
                case "Quote":
                case "On Hold":
                case "Purple":
                    return "Quote";
                case "Waiting for Pickup":
                case "Completed":
                case "Green":
                    return "Waiting for Pickup";
                default:
                    return DefaultFor(order.Status);
            }
        }

        // Determine the default pin from the work order status.
        public static string DefaultFor(string status)
        {
            switch (status)
            {
                case "Waiting for Parts":
                case "Waiting on Part":
                    return "Waiting on Part";
                case "On Hold":
                case "Quote":
                    return "Quote";
                case "Completed":
                case "Waiting for Pickup":
                    return "Waiting for Pickup";
                default:
                    return "In Progress";
            }
        }

        // Return the color that corresponds to the selected pin.
        public static Color ColorFor(string pin)
        {
            switch (pin)
            {
                case "Waiting on Part":
                    return Color.Gold;
                case "Quote":
                    return Color.Plum;
                case "Waiting for Pickup":
                    return Color.LightGreen;
                default:
                    return Color.LightSkyBlue;
            }
        }
        // The status cell uses the actual work order status, not the saved pin.
        public static Color StatusColor(string status)
        {
            if (status == "Cancelled")
            {
                return Color.LightCoral;
            }
            return ColorFor(DefaultFor(status));
        }

        // Add a separate column for the colored circle.
        public static void SetupGrid(DataGridView grid)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = "colStatusPin";
            column.HeaderText = "Pin";
            column.ReadOnly = true;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            column.Width = 48;
            grid.Columns.Add(column);
            column.DisplayIndex = grid.Columns["colStatus"].DisplayIndex;
            grid.CellPainting += PaintPinCell;
        }

        // Display the two saved values independently.
        public static void ShowStatus(DataGridViewRow row, WorkOrder order)
        {
            string pin = Resolve(order);
            row.Cells["colStatusPin"].Value = pin;
            row.Cells["colStatusPin"].ToolTipText = pin;
            row.Cells["colStatus"].Value = order.Status;
            Color color = StatusColor(order.Status);
            row.Cells["colStatus"].Style.BackColor = color;
            row.Cells["colStatus"].Style.SelectionBackColor = color;
            row.Cells["colStatus"].Style.ForeColor = Color.Black;
            row.Cells["colStatus"].Style.SelectionForeColor = Color.Black;
        }

        // Draw a colored circle instead of using an emoji font.
        private static void PaintPinCell(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            DataGridView grid = (DataGridView)sender!;
            if (e.RowIndex < 0 || e.ColumnIndex != grid.Columns["colStatusPin"].Index)
            {
                return;
            }
            e.PaintBackground(e.ClipBounds, true);
            DrawCircle(e.Graphics, e.CellBounds, Convert.ToString(e.Value) ?? "In Progress");
            e.Handled = true;
        }

        // Use the same circle in every form.
        public static void DrawCircle(Graphics graphics, Rectangle bounds, string pin)
        {
            int size = Math.Min(20, Math.Min(bounds.Width, bounds.Height) - 6);
            if (size <= 0)
            {
                return;
            }
            int x = bounds.X + (bounds.Width - size) / 2;
            int y = bounds.Y + (bounds.Height - size) / 2;
            SmoothingMode previousMode = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color color = Color.DodgerBlue;
            if (pin == "Waiting on Part") color = Color.Gold;
            else if (pin == "Quote") color = Color.MediumPurple;
            else if (pin == "Waiting for Pickup") color = Color.ForestGreen;
            using (SolidBrush brush = new SolidBrush(color))
            {
                graphics.FillEllipse(brush, x, y, size, size);
            }
            graphics.SmoothingMode = previousMode;
        }
    }
}
