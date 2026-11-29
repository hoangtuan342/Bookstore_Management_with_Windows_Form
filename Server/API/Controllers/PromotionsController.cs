using TrangSach.Shared.DTO;
using Microsoft.AspNetCore.Mvc;

namespace TrangSach.API.Controllers;

[ApiController]
[Route("api/promotions")]
public sealed class PromotionsController(BookStoreDao dao) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<ManagerPromotionDto>>(StatusCodes.Status200OK)]
    public ActionResult<List<ManagerPromotionDto>> GetPromotions()
    {
        var promos = dao.Promotions.GetAllPromotions();
        return Ok(promos);
    }
}
