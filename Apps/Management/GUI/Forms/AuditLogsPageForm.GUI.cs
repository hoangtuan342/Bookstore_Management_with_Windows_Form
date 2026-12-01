namespace TrangSach.Management.GUI;

internal sealed class AuditLogsPageForm : ManagementGridPageForm
{
    private readonly ComboBox _area = ManagementGridPageForm.Choice(170, new ManagementSearchFilterOption(null, "Mọi chức năng"));
    private readonly DateTimePicker _from = ManagementGridPageForm.Date();
    private readonly DateTimePicker _to = ManagementGridPageForm.Date();

    public AuditLogsPageForm() : base("Nhật ký hệ thống")
    {
        SetSearchPlaceholder("Người thao tác, chức năng, nội dung, mã bản ghi...");
        _area.SelectedValueChanged += (_, _) => RefreshFilter();
        _from.ValueChanged += (_, _) => RefreshFilter();
        _to.ValueChanged += (_, _) => RefreshFilter();
        AddSearchFilterControl(ManagementGridPageForm.FilterLabel("Chức năng"));
        AddSearchFilterControl(_area);
        AddSearchFilterControl(ManagementGridPageForm.FilterLabel("Từ"));
        AddSearchFilterControl(_from);
        AddSearchFilterControl(ManagementGridPageForm.FilterLabel("Đến"));
        AddSearchFilterControl(_to);
        AddAction("Tải nhật ký", "load");
    }

    protected override void OnGridDataBound()
    {
        base.OnGridDataBound();
        try
        {
            void SetHeader(string propertyName, string headerText)
            {
                if (Grid.Columns[propertyName] is { } col)
                {
                    col.HeaderText = headerText;
                }
            }

            SetHeader(nameof(TrangSach.Shared.DTO.ManagerAuditLogDto.Id), "Mã bản ghi");
            SetHeader(nameof(TrangSach.Shared.DTO.ManagerAuditLogDto.OccurredAt), "Thời gian ghi");
            SetHeader(nameof(TrangSach.Shared.DTO.ManagerAuditLogDto.ActorName), "Người thao tác");
            SetHeader(nameof(TrangSach.Shared.DTO.ManagerAuditLogDto.ActorCode), "Mã người dùng");
            SetHeader(nameof(TrangSach.Shared.DTO.ManagerAuditLogDto.ActorRole), "Vai trò");
            SetHeader(nameof(TrangSach.Shared.DTO.ManagerAuditLogDto.Action), "Hành động");
            SetHeader(nameof(TrangSach.Shared.DTO.ManagerAuditLogDto.Area), "Chức năng");
            SetHeader(nameof(TrangSach.Shared.DTO.ManagerAuditLogDto.Resource), "Tài nguyên / Đối tượng");
            SetHeader(nameof(TrangSach.Shared.DTO.ManagerAuditLogDto.StatusCode), "Trạng thái HTTP");
            SetHeader(nameof(TrangSach.Shared.DTO.ManagerAuditLogDto.IpAddress), "Địa chỉ IP");

            if (Grid.Columns[nameof(TrangSach.Shared.DTO.ManagerAuditLogDto.OccurredAt)] is { } timeCol)
            {
                timeCol.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            }
        }
        catch { }
    }

    protected override bool HasAdditionalFilters => ManagementGridPageForm.Value(_area) is not null || _from.Checked || _to.Checked;

    protected override List<object>? FilterRowsByBus(List<object> allRows, string query)
    {
        var logs = allRows.OfType<TrangSach.Shared.DTO.ManagerAuditLogDto>().ToList();
        var filtered = TrangSach.BUS.AdminLogsService.SearchAuditLogsAdvanced(
            logs,
            keyword: query,
            area: ManagementGridPageForm.Value(_area),
            fromDate: _from.Checked ? _from.Value.Date : null,
            toDate: _to.Checked ? _to.Value.Date : null);
        return filtered.Cast<object>().ToList();
    }

    protected override void OnDataSourceRefreshed(List<object> rows) =>
        ManagementGridPageForm.SetValues(_area, rows.OfType<TrangSach.Shared.DTO.ManagerAuditLogDto>().Select(log => log.Area), "Mọi chức năng");
}



