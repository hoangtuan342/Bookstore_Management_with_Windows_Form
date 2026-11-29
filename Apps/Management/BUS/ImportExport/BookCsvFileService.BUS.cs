using TrangSach.Shared.DTO;
using System.Globalization;
using System.Text;

namespace TrangSach.Management.BUS;

public sealed record BookCsvRow(string Title, decimal SalePrice, string Unit, string CategoryId, int? PublisherId, List<int> AuthorIds);

public sealed class BookCsvFileService
{
    public void Export(List<(BookItemDto Book, ManagerBookDetailsDto Details)> books, string path)
    {
        var rows = new List<string> { "Title;Price;Unit;CategoryId;PublisherId;AuthorIds" };
        rows.AddRange(books.Select(row => string.Join(';',
            Escape(row.Details.Title), row.Details.SalePrice.ToString(CultureInfo.InvariantCulture), Escape(row.Details.Unit),
            Escape(row.Details.CategoryId), row.Details.PublisherId?.ToString(CultureInfo.InvariantCulture) ?? "", string.Join(',', row.Details.AuthorIds))));
        File.WriteAllLines(path, rows, new UTF8Encoding(true));
    }

    public List<BookCsvRow> ReadForImport(string path)
    {
        var lines = File.ReadAllLines(path, Encoding.UTF8).Where(line => !string.IsNullOrWhiteSpace(line)).ToList();
        if (lines.Count < 2) return [];

        var headerLine = lines[0];
        char delimiter = headerLine.Contains(';') ? ';' : ',';
        var headers = headerLine.Split(delimiter).Select((h, i) => (Header: h.Trim(), Index: i))
            .ToDictionary(x => x.Header, x => x.Index, StringComparer.OrdinalIgnoreCase);

        int Col(params string[] names)
        {
            foreach (var n in names) if (headers.TryGetValue(n, out var idx)) return idx;
            throw new InvalidDataException($"Mỗi dòng cần có {names[0]} (hỗ trợ phân cách bằng ';' hoặc ',').");
        }

        int idxTitle = Col("Title", "Tên sách");
        int idxPrice = Col("SalePrice", "Price", "Giá bán", "Đơn giá");
        int idxUnit = Col("Unit", "Đơn vị tính");
        int idxCat = Col("CategoryId", "Category", "Mã thể loại");
        int idxPub = Col("PublisherId", "Publisher", "Mã NXB");
        int idxAuthors = Col("AuthorIds", "Authors", "Mã tác giả");

        var result = new List<BookCsvRow>();
        foreach (var line in lines.Skip(1))
        {
            var fields = line.Split(delimiter);
            string At(int idx) => idx < fields.Length ? fields[idx].Trim().Trim('"') : string.Empty;

            var title = At(idxTitle);
            var unit = At(idxUnit);
            var category = At(idxCat);
            if (title.Length == 0 && unit.Length == 0 && category.Length == 0) continue;

            if (!decimal.TryParse(At(idxPrice), NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
                throw new InvalidDataException($"Dòng '{title}' có đơn giá không hợp lệ.");

            int? publisherId = int.TryParse(At(idxPub), out var publisher) ? publisher : null;
            var authorIds = At(idxAuthors).Split([',', ';', '|'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(value => int.TryParse(value, out var id) ? id : throw new InvalidDataException($"AuthorIds của '{title}' phải là danh sách ID số nguyên."))
                .ToList();

            result.Add(new BookCsvRow(title, price, unit, category, publisherId, authorIds));
        }
        return result;
    }

    private static string Escape(string value) => value.Replace(";", ",").Replace("\r", " ").Replace("\n", " ");
}



