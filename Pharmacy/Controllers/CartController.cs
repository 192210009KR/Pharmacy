using Microsoft.AspNetCore.Mvc;
using Pharmacy.DTOs;
using Pharmacy.Services;

namespace Pharmacy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly CartService _service;

        public CartController(CartService service)
        {
            _service = service;
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add(AddToCartDto dto)
        {
            var result = await _service.AddToCartAsync(dto);
            return Ok(result);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> Get(int userId)
        {
            var data = await _service.GetCartAsync(userId);
            return Ok(data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.RemoveCartItemAsync(id);
            return Ok(result);
        }
    }
}