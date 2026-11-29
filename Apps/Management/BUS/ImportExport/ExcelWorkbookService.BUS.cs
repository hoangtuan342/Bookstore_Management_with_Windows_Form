using System.Globalization;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace TrangSach.Management.BUS;

public sealed record ExcelSheetData(string Name, List<object?[]> Rows);

public sealed class ExcelWorkbookService
{
    public void Write(string path, List<ExcelSheetData> sheets)
    {
        if (sheets.Count == 0) throw new ArgumentException("Workbook cần ít nhất một trang tính.", nameof(sheets));
        IWorkbook workbook = Path.GetExtension(path).Equals(".xls", StringComparison.OrdinalIgnoreCase)
            ? new HSSFWorkbook()
            : new XSSFWorkbook();
        using (workbook)
        {
            var dataFormat = workbook.CreateDataFormat();
            short currencyFormat = dataFormat.GetFormat("#,##0");

            // Fonts
            var fontTitle = workbook.CreateFont();
            fontTitle.FontName = "Segoe UI";
            fontTitle.FontHeightInPoints = 12;
            fontTitle.IsBold = true;
            fontTitle.Color = IndexedColors.DarkGreen.Index;

            var fontHeader = workbook.CreateFont();
            fontHeader.FontName = "Segoe UI";
            fontHeader.FontHeightInPoints = 10;
            fontHeader.IsBold = true;
            fontHeader.Color = IndexedColors.White.Index;

            var fontBold = workbook.CreateFont();
            fontBold.FontName = "Segoe UI";
            fontBold.FontHeightInPoints = 10;
            fontBold.IsBold = true;

            var fontNormal = workbook.CreateFont();
            fontNormal.FontName = "Segoe UI";
            fontNormal.FontHeightInPoints = 10;

            // Styles
            var styleTitle = workbook.CreateCellStyle();
            styleTitle.SetFont(fontTitle);
            styleTitle.Alignment = HorizontalAlignment.Left;
            styleTitle.VerticalAlignment = VerticalAlignment.Center;

            var styleHeader = workbook.CreateCellStyle();
            styleHeader.SetFont(fontHeader);
            styleHeader.FillForegroundColor = IndexedColors.SeaGreen.Index;
            styleHeader.FillPattern = FillPattern.SolidForeground;
            styleHeader.Alignment = HorizontalAlignment.Center;
            styleHeader.VerticalAlignment = VerticalAlignment.Center;
            styleHeader.BorderTop = BorderStyle.Thin;
            styleHeader.BorderBottom = BorderStyle.Thin;
            styleHeader.BorderLeft = BorderStyle.Thin;
            styleHeader.BorderRight = BorderStyle.Thin;

            var styleText = workbook.CreateCellStyle();
            styleText.SetFont(fontNormal);
            styleText.Alignment = HorizontalAlignment.Left;
            styleText.VerticalAlignment = VerticalAlignment.Center;
            styleText.BorderTop = BorderStyle.Thin;
            styleText.BorderBottom = BorderStyle.Thin;
            styleText.BorderLeft = BorderStyle.Thin;
            styleText.BorderRight = BorderStyle.Thin;

            var styleNumber = workbook.CreateCellStyle();
            styleNumber.SetFont(fontNormal);
            styleNumber.DataFormat = currencyFormat;
            styleNumber.Alignment = HorizontalAlignment.Right;
            styleNumber.VerticalAlignment = VerticalAlignment.Center;
            styleNumber.BorderTop = BorderStyle.Thin;
            styleNumber.BorderBottom = BorderStyle.Thin;
            styleNumber.BorderLeft = BorderStyle.Thin;
            styleNumber.BorderRight = BorderStyle.Thin;

            var styleTotalText = workbook.CreateCellStyle();
            styleTotalText.SetFont(fontBold);
            styleTotalText.FillForegroundColor = IndexedColors.Grey25Percent.Index;
            styleTotalText.FillPattern = FillPattern.SolidForeground;
            styleTotalText.Alignment = HorizontalAlignment.Left;
            styleTotalText.VerticalAlignment = VerticalAlignment.Center;
            styleTotalText.BorderTop = BorderStyle.Thin;
            styleTotalText.BorderBottom = BorderStyle.Double;
            styleTotalText.BorderLeft = BorderStyle.Thin;
            styleTotalText.BorderRight = BorderStyle.Thin;

            var styleTotalNumber = workbook.CreateCellStyle();
            styleTotalNumber.SetFont(fontBold);
            styleTotalNumber.DataFormat = currencyFormat;
            styleTotalNumber.FillForegroundColor = IndexedColors.Grey25Percent.Index;
            styleTotalNumber.FillPattern = FillPattern.SolidForeground;
            styleTotalNumber.Alignment = HorizontalAlignment.Right;
            styleTotalNumber.VerticalAlignment = VerticalAlignment.Center;
            styleTotalNumber.BorderTop = BorderStyle.Thin;
            styleTotalNumber.BorderBottom = BorderStyle.Double;
            styleTotalNumber.BorderLeft = BorderStyle.Thin;
            styleTotalNumber.BorderRight = BorderStyle.Thin;

            foreach (var source in sheets)
            {
                var sheet = workbook.CreateSheet(SafeSheetName(source.Name));
                sheet.DisplayGridlines = true;

                for (var rowIndex = 0; rowIndex < source.Rows.Count; rowIndex++)
                {
                    var rowData = source.Rows[rowIndex];
                    if (rowData.Length == 0) continue;

                    var row = sheet.CreateRow(rowIndex);
                    row.HeightInPoints = 20;

                    // Kiểm tra xem dòng này có phải là dòng tiêu đề lớn hoặc dòng tổng cộng không
                    bool isTitleRow = rowIndex == 0 && rowData.Length == 1;
                    bool isTotalRow = rowData.Length > 0 && (rowData[0]?.ToString() is "TC" or "TC (Tổng cộng)" or "Lợi nhuận");
                    bool isTableHeader = rowIndex >= 2 && rowData.All(c => c is not null and not decimal and not double and not float and not int and not long);

                    if (isTitleRow) row.HeightInPoints = 26;

                    for (var column = 0; column < rowData.Length; column++)
                    {
                        var value = rowData[column];
                        var cell = row.CreateCell(column);

                        if (isTitleRow)
                        {
                            cell.CellStyle = styleTitle;
                            cell.SetCellValue(value?.ToString() ?? "");
                            continue;
                        }

                        if (isTableHeader)
                        {
                            cell.CellStyle = styleHeader;
                            cell.SetCellValue(value?.ToString() ?? "");
                            continue;
                        }

                        if (value is null)
                        {
                            cell.CellStyle = isTotalRow ? styleTotalText : styleText;
                            continue;
                        }

                        switch (value)
                        {
                            case byte or short or int or long or float or double or decimal:
                                cell.CellStyle = isTotalRow ? styleTotalNumber : styleNumber;
                                cell.SetCellValue(Convert.ToDouble(value, CultureInfo.InvariantCulture));
                                break;
                            case DateTime date:
                                cell.CellStyle = isTotalRow ? styleTotalText : styleText;
                                cell.SetCellValue(date.ToString("dd/MM/yyyy HH:mm"));
                                break;
                            case bool boolean:
                                cell.CellStyle = isTotalRow ? styleTotalText : styleText;
                                cell.SetCellValue(boolean ? "Có" : "Không");
                                break;
                            default:
                                cell.CellStyle = isTotalRow ? styleTotalText : styleText;
                                cell.SetCellValue(Convert.ToString(value, CultureInfo.CurrentCulture));
                                break;
                        }
                    }
                }

                // Căn độ rộng cột tự động và cộng thêm padding để không bao giờ bị cắt chữ / tràn cột
                int maxCols = source.Rows.Select(row => row.Length).DefaultIfEmpty().Max();
                for (var column = 0; column < maxCols; column++)
                {
                    sheet.AutoSizeColumn(column);
                    double currentWidth = sheet.GetColumnWidth(column);
                    // Cộng thêm ~4 ký tự padding để số và chữ không dính sát viền
                    int newWidth = (int)Math.Min(Math.Max(currentWidth + 1200, 3200), 22000);
                    sheet.SetColumnWidth(column, newWidth);
                }
            }
            using var stream = File.Create(path);
            workbook.Write(stream, leaveOpen: true);
        }
    }

    public List<string[]> ReadFirstSheet(string path)
    {
        using var stream = File.OpenRead(path);
        using var workbook = WorkbookFactory.Create(stream);
        if (workbook.NumberOfSheets == 0) throw new InvalidDataException("Workbook không có trang tính.");
        var sheet = workbook.GetSheetAt(0);
        var formatter = new DataFormatter(CultureInfo.InvariantCulture);
        var evaluator = workbook.GetCreationHelper().CreateFormulaEvaluator();
        var result = new List<string[]>();
        for (var rowIndex = sheet.FirstRowNum; rowIndex <= sheet.LastRowNum; rowIndex++)
        {
            var row = sheet.GetRow(rowIndex);
            if (row is null) { result.Add([]); continue; }
            var values = new string[Math.Max((int)row.LastCellNum, 0)];
            for (var column = row.FirstCellNum; column >= 0 && column < row.LastCellNum; column++)
                values[column] = formatter.FormatCellValue(row.GetCell(column), evaluator).Trim();
            result.Add(values);
        }
        return result;
    }

    private static string SafeSheetName(string value)
    {
        var name = string.Concat(value.Select(character => "[]:*?/\\".Contains(character) ? ' ' : character)).Trim();
        if (name.Length == 0) name = "Sheet";
        return name[..Math.Min(name.Length, 31)];
    }
}


