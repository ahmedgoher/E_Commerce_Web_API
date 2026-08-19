using E_Commerce_Web_API.DTOs;
using E_Commerce_Web_API.Repositories;
using E_Commerce_Web_API.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer")]
    //في هنا المفروض اضيف الرول كستومر بس في الاخر عشان اختبر صح دلوقتي 
    public class CartsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICartService _cartService;
        public CartsController(IUnitOfWork unitOfWork, ICartService cartService)
        {
            _unitOfWork = unitOfWork;
            _cartService= cartService;
        }
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //var userId = "3c23247e-dd32-4ea7-8940-a7b4c44a76b1";
            if (userId == null)
            {
                return Unauthorized();
            }
            var customer = await _unitOfWork.Customers.GetByUserIdAsync(userId);
            if (customer == null)
            {
                return NotFound("Customer not found");
            }
            var cart = await _unitOfWork.Carts.GetByCustomerIdAsync(customer.Id);
            if (cart == null) 
            {
                return NotFound("Cart not found");

            }

            var cartDto = new CartReadDto
            {
                Id = cart.Id,
                CustomerId = cart.CustomerId,
                Items = cart.CartItems.Select(item => new CartItemReadDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    Price = item.Product.Price,
                    Quantity = item.Quantity
                }).ToList()
            };

            return Ok(cartDto);
        }
        [HttpPost("item")]
        public async Task<IActionResult> AddItem(AddCartItemDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //var userId = "3c23247e-dd32-4ea7-8940-a7b4c44a76b1";

            if (userId == null)
            {
                return Unauthorized();
            }

            var customer = await _unitOfWork.Customers
                .GetByUserIdAsync(userId);

            if (customer == null)
            {
                return NotFound("Customer not found");
            }

            await _cartService.AddToCartAsync(
                customer.Id,
                model);

            return Ok("Product added to cart");
        }
        [HttpPut("items/{itemId}")]
        public async Task<IActionResult> UpdateItem(
    int itemId,
    UpdateCartItemDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirstValue( ClaimTypes.NameIdentifier);
            //var userId = "3c23247e-dd32-4ea7-8940-a7b4c44a76b1";

            if (userId == null)
            {
                return Unauthorized();
            }

            var customer = await _unitOfWork.Customers
                .GetByUserIdAsync(userId);

            if (customer == null)
            {
                return NotFound("Customer not found");
            }

            try
            {
                await _cartService.UpdateCartItemAsync(
                    customer.Id,
                    itemId,
                    model);

                return Ok("Cart item updated successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("items/{itemId}")]
        public async Task<IActionResult> DeleteItem(int itemId) {
            var userId = User.FindFirstValue( ClaimTypes.NameIdentifier);

            //var userId = "3c23247e-dd32-4ea7-8940-a7b4c44a76b1";

            if (userId == null)
            {
                return Unauthorized();
            }

            var customer = await _unitOfWork.Customers
                .GetByUserIdAsync(userId);

            if (customer == null)
            {
                return NotFound("Customer not found");
            }

            try
            {
                
                await _cartService.RemoveFromCartAsync(customer.Id, itemId);

                return Ok("Item removed from cart successfully");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //var userId = "3c23247e-dd32-4ea7-8940-a7b4c44a76b1";

            if (userId == null)
                return Unauthorized();

            var customer = await _unitOfWork.Customers
                .GetByUserIdAsync(userId);

            if (customer == null)
                return NotFound("Customer not found");

            try
            {
                await _cartService.ClearCartAsync(customer.Id);

                return Ok("Cart cleared successfully");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }


    }
}
