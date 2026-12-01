using TrangSach.Shared.DTO;

namespace TrangSach.Management.GUI;

internal sealed class BooksPageForm : ManagementGridPageForm
{
    private readonly ComboBox _category = ManagementGridPageForm.Choice(155, new ManagementSearchFilterOption(null, "Mọi thể loại"));
    private readonly ComboBox _stock = ManagementGridPageForm.Choice(145,
        new ManagementSearchFilterOption(null, "Mọi tình trạng kho"), new ManagementSearchFilterOption("in", "Còn hàng"), new ManagementSearchFilterOption("out", "Hết hàng"));
    private readonly NumericUpDown _minimumPrice = CreatePriceFilter();
    private readonly NumericUpDown _maximumPrice = CreatePriceFilter();

    public BooksPageForm(Func<string, List<ManagerAuthorDto>>? authorLookup = null) : base("Sách")
    {
        SetSearchPlaceholder("Tên sách, tác giả, mã sách, thể loại...");
        _category.SelectedValueChanged += (_, _) => RefreshFilter();
        _stock.SelectedValueChanged += (_, _) => RefreshFilter();
        _minimumPrice.ValueChanged += (_, _) => RefreshFilter();
        _maximumPrice.ValueChanged += (_, _) => RefreshFilter();
        AddSearchFilterControl(ManagementGridPageForm.FilterLabel("Thể loại"));
        AddSearchFilterControl(_category);
        AddSearchFilterControl(ManagementGridPageForm.FilterLabel("Tồn kho"));
        AddSearchFilterControl(_stock);
        AddSearchFilterControl(ManagementGridPageForm.FilterLabel("Giá từ"));
        AddSearchFilterControl(_minimumPrice);
        AddSearchFilterControl(ManagementGridPageForm.FilterLabel("đến"));
        AddSearchFilterControl(_maximumPrice);

        var detailGrid = CreateDetailGrid();
        detailGrid.DataBindingComplete += (_, _) =>
        {
            try
            {
                if (detailGrid.Columns["Id"] is { } idCol) idCol.HeaderText = "Mã tác giả";
                if (detailGrid.Columns["Name"] is { } nameCol) nameCol.HeaderText = "Tên tác giả";
                if (detailGrid.Columns["Biography"] is { } bioCol) bioCol.HeaderText = "Tiểu sử";
            }
            catch { }
        };
        SetDetailsView(detailGrid, "CHI TIẾT TÁC GIẢ · Chọn một cuốn sách phía trên để xem danh sách tác giả");

        Grid.SelectionChanged += (_, _) =>
        {
            if (Grid.CurrentRow?.DataBoundItem is not TrangSach.Shared.DTO.BookItemDto book)
            {
                detailGrid.DataSource = null;
                SetDetailsTitle("CHI TIẾT TÁC GIẢ · Chọn một cuốn sách phía trên để xem danh sách tác giả");
                return;
            }

            var authors = authorLookup?.Invoke(book.Id) ?? new List<ManagerAuthorDto>();
            SetDetailsTitle($"CHI TIẾT SÁCH: {book.Title} ({book.Id}) · Tồn kho: {book.AvailableStock:N0} · {authors.Count} tác giả");
            detailGrid.DataSource = authors;
        };

        AddAction("Tải", "load");
        AddAction("Thêm", "add");
        AddAction("Sửa", "edit");
        AddAction("Xóa", "delete");
        AddAction("Ẩn sách", "hide");
        AddAction("Nhập sách (CSV/Excel)", "import");
        AddAction("Xuất sách (Excel/CSV)", "export");
    }

    protected override void OnGridDataBound()
    {
        base.OnGridDataBound();
        try
        {
            ConfigureBookGridColumns();
        }
        catch
        {
            // Bỏ qua lỗi định dạng cột nếu DataGridView chưa render layout xong
        }
    }

    private void ConfigureBookGridColumns()
    {
        if (Grid.Columns.Count == 0) return;

        void SetHeader(string propertyName, string headerText, bool visible = true, int? width = null)
        {
            if (Grid.Columns[propertyName] is { } col)
            {
                col.HeaderText = headerText;
                col.Visible = visible;
                if (width.HasValue)
                {
                    col.Width = width.Value;
                }
            }
        }

        void HideColumn(string propertyName)
        {
            if (Grid.Columns[propertyName] is { } col)
            {
                col.Visible = false;
            }
        }

        // 1. Các cột hiển thị chính
        SetHeader(nameof(TrangSach.Shared.DTO.BookItemDto.Id), "Mã sách", true, 110);
        SetHeader(nameof(TrangSach.Shared.DTO.BookItemDto.Title), "Tên sách", true, 220);
        SetHeader(nameof(TrangSach.Shared.DTO.BookItemDto.Author), "Tác giả", true, 160);
        SetHeader(nameof(TrangSach.Shared.DTO.BookItemDto.Category), "Thể loại", true, 120);
        SetHeader(nameof(TrangSach.Shared.DTO.BookItemDto.Price), "Giá bán (VNĐ)", true, 120);
        SetHeader(nameof(TrangSach.Shared.DTO.BookItemDto.CoverStyle), "Đơn vị tính", true, 95);
        SetHeader(nameof(TrangSach.Shared.DTO.BookItemDto.AvailableStock), "Tồn kho", true, 85);
        SetHeader(nameof(TrangSach.Shared.DTO.BookItemDto.Publisher), "Nhà xuất bản", true, 140);
        SetHeader(nameof(TrangSach.Shared.DTO.BookItemDto.Label), "Trạng thái", true, 110);

        // 2. Ẩn các cột phụ / kỹ thuật để bảng gọn gàng, không phải cuộn ngang
        HideColumn(nameof(TrangSach.Shared.DTO.BookItemDto.Description));
        HideColumn(nameof(TrangSach.Shared.DTO.BookItemDto.CoverImagePath));
        HideColumn(nameof(TrangSach.Shared.DTO.BookItemDto.Isbn));
        HideColumn(nameof(TrangSach.Shared.DTO.BookItemDto.OriginalPrice));
        HideColumn(nameof(TrangSach.Shared.DTO.BookItemDto.DiscountPercent));
        HideColumn(nameof(TrangSach.Shared.DTO.BookItemDto.PromotionName));
        HideColumn(nameof(TrangSach.Shared.DTO.BookItemDto.PromotionType));

        if (Grid.Columns[nameof(TrangSach.Shared.DTO.BookItemDto.Price)] is { } priceCol)
        {
            priceCol.DefaultCellStyle.Format = "N0";
            priceCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        if (Grid.Columns[nameof(TrangSach.Shared.DTO.BookItemDto.AvailableStock)] is { } stockCol)
        {
            stockCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }

    protected override bool HasAdditionalFilters => ManagementGridPageForm.Value(_category) is not null
        || ManagementGridPageForm.Value(_stock) is not null || _minimumPrice.Value > 0 || _maximumPrice.Value > 0;

    protected override List<object>? FilterRowsByBus(List<object> allRows, string query)
    {
        var books = allRows.OfType<TrangSach.Shared.DTO.BookItemDto>().ToList();
        var filtered = TrangSach.BUS.AdminBookService.SearchBooksAdvanced(
            books,
            keyword: query,
            category: ManagementGridPageForm.Value(_category),
            stockStatus: ManagementGridPageForm.Value(_stock),
            minPrice: _minimumPrice.Value > 0 ? _minimumPrice.Value : null,
            maxPrice: _maximumPrice.Value > 0 ? _maximumPrice.Value : null);
        return filtered.Cast<object>().ToList();
    }

    protected override void OnDataSourceRefreshed(List<object> rows) =>
        ManagementGridPageForm.SetValues(_category, rows.OfType<TrangSach.Shared.DTO.BookItemDto>().Select(book => book.Category), "Mọi thể loại");

    private static NumericUpDown CreatePriceFilter() => new()
    {
        Minimum = 0,
        Maximum = 1_000_000_000,
        DecimalPlaces = 0,
        ThousandsSeparator = true,
        Width = 105,
        Font = new Font("Segoe UI", 8.5f),
        Margin = new Padding(2, 3, 5, 0)
    };
}



