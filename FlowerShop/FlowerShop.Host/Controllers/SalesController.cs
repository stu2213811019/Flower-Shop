using FlowerShop.BL.Interfaces;
using FlowerShop.Models.Requests;
using FlowerShop.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly ISellFlower _sellFlower;

        public SalesController(ISellFlower sellFlower)
        {
            _sellFlower = sellFlower;
        }

        [HttpPost(nameof(Sell))]
        [ProducesResponseType(typeof(SellFlowerResult), StatusCodes.Status200OK)]
        public IActionResult Sell([FromBody] SellFlowerRequest request)
        {
            var result = _sellFlower.Sell(request);
            return Ok(result);
        }
    }
}
