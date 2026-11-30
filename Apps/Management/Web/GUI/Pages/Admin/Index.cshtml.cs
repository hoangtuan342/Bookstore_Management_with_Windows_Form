using Microsoft.AspNetCore.Authorization;
using TrangSach.Management.Web.BUS;
using TrangSach.Shared.DTO;
using TrangSach.Shared.Security;

namespace TrangSach.Management.Web.GUI.Pages.Admin;

[Authorize(Roles = StaffRoles.ManagerOrAccountant)]
public sealed class IndexModel(ManagementWebApiClient api) : AdminPageModel
{
    public ManagerReportDto? WeeklyTrend { get; private set; }
    public async Task OnGetAsync(CancellationToken ct)
    {
        var trendTask = api.GetReportAsync(Token, 7, ct);
        WeeklyTrend = await trendTask;
        ViewData["Title"] = "Tổng quan";
    }
    public int BarHeight(decimal value) => 5;
}
