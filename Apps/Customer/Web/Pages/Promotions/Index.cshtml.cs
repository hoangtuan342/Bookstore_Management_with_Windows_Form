using Microsoft.AspNetCore.Mvc.RazorPages;
using TrangSach.Customer.BUS;
using TrangSach.Shared.DTO;

namespace TrangSach.Customer.Web.Pages.Promotions;

public sealed class IndexModel(CustomerWebApiClient api) : PageModel
{
    public List<ManagerPromotionDto> ActivePromotions { get; private set; } = [];
    public List<ManagerPromotionDto> UpcomingPromotions { get; private set; } = [];
    public List<ManagerPromotionDto> PastPromotions { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken ct)
    {
        ViewData["Title"] = "Chương trình khuyến mãi";
        var all = await api.GetPromotionsAsync(ct);
        var now = DateTime.Now;

        ActivePromotions = all
            .Where(p => p.StartsAt <= now && p.EndsAt >= now)
            .OrderBy(p => p.EndsAt)
            .ToList();

        UpcomingPromotions = all
            .Where(p => p.StartsAt > now)
            .OrderBy(p => p.StartsAt)
            .ToList();

        PastPromotions = all
            .Where(p => p.EndsAt < now)
            .OrderByDescending(p => p.EndsAt)
            .Take(5)
            .ToList();
    }
}
