using TrangSach.Shared.DTO;
using TrangSach.DAO;
using Microsoft.AspNetCore.Mvc;

namespace TrangSach.API.Controllers;

[ApiController]
[Route("api/promotions")]
public sealed class PromotionsController(PromotionDao promotionDao) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<ManagerPromotionDto>>(StatusCodes.Status200OK)]
    public ActionResult<List<ManagerPromotionDto>> GetPromotions()
    {
        var promos = promotionDao.GetAllPromotions();
        return Ok(promos);
    }
}
