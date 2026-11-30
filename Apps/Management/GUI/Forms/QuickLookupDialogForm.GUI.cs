using System.Data;

namespace TrangSach.Management.GUI;

/// <summary>
/// Form hỗ trợ tra cứu nhanh thông tin (Sách, Khách hàng, Nhân viên, Nhà cung cấp).
/// Đáp ứng Yêu cầu 4 trong Đồ án:
/// "4. Tạo nút [...] hỗ trợ tìm kiếm -> lấy thông tin -> điền form: sử dụng biến static"
/// </summary>
public class QuickLookupDialogForm : Form
{
    // Biến static lưu trữ kết quả chọn để form cha lấy ra điền vào các control
    public static string? SelectedId { get; set; }
    public static string? SelectedName { get; set; }
    public static string? SelectedExtra { get; set; }

    private readonly TextBox _txtSearch = new();
    private readonly DataGridView _grid = new();
    private readonly Button _btnSelect = new();
    private readonly Button _btnCancel = new();
    private readonly DataTable _rawTable;

    public QuickLookupDialogForm(string title, DataTable data, string idColumn, string nameColumn, string? extraColumn = null)
    {
        Text = $"Tra cứu - {title}";
        Size = new Size(650, 480);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        _rawTable = data;

        // Reset static variables
        SelectedId = null;
        SelectedName = null;
        SelectedExtra = null;

        var mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1,
            Padding = new Padding(12)
        };
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));

        // Panel tìm kiếm
        var searchPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        searchPanel.Controls.Add(new Label { Text = "🔍 Tìm nhanh:", AutoSize = true, Margin = new Padding(0, 6, 6, 0), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
        _txtSearch.Width = 320;
        _txtSearch.Font = new Font("Segoe UI", 9.5f);
        _txtSearch.TextChanged += (_, _) => FilterData();
        searchPanel.Controls.Add(_txtSearch);
        mainLayout.Controls.Add(searchPanel, 0, 0);

        // DataGridView
        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.AllowUserToAddRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.RowHeadersVisible = false;
        _grid.DataSource = _rawTable;
        _grid.DoubleClick += (_, _) => DoSelect(idColumn, nameColumn, extraColumn);
        mainLayout.Controls.Add(_grid, 0, 1);

        // Nút chọn & hủy
        var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Margin = new Padding(0) };
        _btnCancel.Text = "Đóng";
        _btnCancel.DialogResult = DialogResult.Cancel;
        _btnCancel.Font = new Font("Segoe UI", 9f);
        _btnCancel.Size = new Size(85, 32);

        _btnSelect.Text = "✓ Chọn";
        _btnSelect.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        _btnSelect.BackColor = Color.FromArgb(69, 107, 80);
        _btnSelect.ForeColor = Color.White;
        _btnSelect.FlatStyle = FlatStyle.Flat;
        _btnSelect.Size = new Size(95, 32);
        _btnSelect.Click += (_, _) => DoSelect(idColumn, nameColumn, extraColumn);

        buttonPanel.Controls.Add(_btnCancel);
        buttonPanel.Controls.Add(_btnSelect);
        mainLayout.Controls.Add(buttonPanel, 0, 2);

        Controls.Add(mainLayout);
    }

    private void FilterData()
    {
        if (_rawTable.DefaultView == null) return;
        var kw = _txtSearch.Text.Trim().Replace("'", "''");
        if (string.IsNullOrEmpty(kw))
        {
            _rawTable.DefaultView.RowFilter = string.Empty;
            return;
        }

        var filterParts = new List<string>();
        foreach (DataColumn col in _rawTable.Columns)
        {
            if (col.DataType == typeof(string))
            {
                filterParts.Add($"[{col.ColumnName}] LIKE '%{kw}%'");
            }
        }

        if (filterParts.Count > 0)
        {
            _rawTable.DefaultView.RowFilter = string.Join(" OR ", filterParts);
        }
    }

    private void DoSelect(string idCol, string nameCol, string? extraCol)
    {
        if (_grid.CurrentRow == null) return;

        var rowView = _grid.CurrentRow.DataBoundItem as DataRowView;
        if (rowView != null)
        {
            SelectedId = rowView[idCol]?.ToString();
            SelectedName = rowView[nameCol]?.ToString();
            if (!string.IsNullOrEmpty(extraCol) && rowView.Row.Table.Columns.Contains(extraCol))
            {
                SelectedExtra = rowView[extraCol]?.ToString();
            }
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
