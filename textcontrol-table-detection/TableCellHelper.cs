using System.Collections.Generic;
using TXTextControl;

namespace TextControl.TableDetection
{
    internal static class TableCellHelper
    {
        public static TableCell? FindDirectCell(Table table, int rowNumber, int columnNumber)
        {
            foreach (TableCell cell in table.Cells)
            {
                if (cell.Row == rowNumber && cell.Column == columnNumber)
                    return cell;
            }

            return null;
        }

        public static IEnumerable<TableCell> GetCellsInRow(Table table, int rowNumber)
        {
            foreach (TableCell cell in table.Cells)
            {
                if (cell.Row == rowNumber)
                    yield return cell;
            }
        }

        public static IEnumerable<TableCell> GetCellsInColumn(Table table, int columnNumber)
        {
            foreach (TableCell cell in table.Cells)
            {
                if (cell.Column == columnNumber)
                    yield return cell;
            }
        }

        public static string? SafeGetCellText(TableCell? cell)
        {
            if (cell == null)
                return null;

            try
            {
                return cell.Text;
            }
            catch (TXTextControl.TextEditorException)
            {
                return null;
            }
        }
    }
}
