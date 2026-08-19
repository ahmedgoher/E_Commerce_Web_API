using E_Commerce_Web_API.DTOs;
using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public OrdersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork=unitOfWork;
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _unitOfWork.Orders.GetAllWithCustomerAsync();

            var readOrderDto = orders.Select(o => new OrderDiplayDto
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                OrderStatus = o.OrderStatus,
                CustomerName = o.Customer.User.FullName
            });
            return Ok(readOrderDto);

        }
        [Authorize(Roles = "Admin")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var orders = await _unitOfWork.Orders.GetByIDWithAllinfoAsync(id);
            if (orders == null)
            {
                return NotFound();
            }
            var items = new OrderDetailsDto
            {
                Id = orders.Id,
                OrderDate = orders.OrderDate,
                TotalAmount = orders.TotalAmount,
                OrderStatus = orders.OrderStatus,
                CustomerName = orders.Customer.User.FullName,
           
            };
            foreach (var item in orders.OrderItems)
            {
                items.Items.Add(new OrderItemDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });
            }

            return Ok(items);

        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> EditStatus(int id, [FromBody] EditOrderStatusDto EOSdto) 
        {
            if (id != EOSdto.Id)
            {
                return BadRequest();
            }
            var order= await _unitOfWork.Orders.GetOrderByID(id);
            if (order == null)
            {
                return NotFound();
            }
            order.OrderStatus = EOSdto.OrderStatus;
            await _unitOfWork.CompleteAsync();
            return NoContent();
        }
        [HttpPost("checkout")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Checkout(CheckoutDto model)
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
            var cart = await _unitOfWork.Carts
    .GetByCustomerIdAsync(customer.Id);

            if (cart == null)
            {
                return NotFound("Cart not found");
            }
            if (!cart.CartItems.Any())
            {
                return BadRequest("Cart is empty");
            }
            var order = new Order
            {
                CustomerId = customer.Id,
                OrderDate = DateTime.Now,
                OrderStatus = "Pending",
                TotalAmount = 0
            };

            foreach (var cartItem in cart.CartItems)
            {
                if (cartItem.Product.StockQuantity < cartItem.Quantity)
                {
                    return BadRequest(
                        $"Not enough stock for {cartItem.Product.Name}"
                    );
                }

                var orderItem = new OrderItem
                {
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.Product.Price
                };

                order.OrderItems.Add(orderItem);

                order.TotalAmount +=
                    cartItem.Product.Price * cartItem.Quantity;

                cartItem.Product.StockQuantity -= cartItem.Quantity;
            }
            await _unitOfWork.Orders.AddAsync(order);
            var payment = new Payment
            {
                Amount = order.TotalAmount,
                PaymentMethod = model.PaymentMethod,
                PaymentStatus = "Pending",
                PaymentDate = DateTime.Now,
                Order = order
            };

            await _unitOfWork.Payments.AddAsync(payment);

            foreach (var item in cart.CartItems.ToList())
            {
                _unitOfWork.CartItems.Delete(item);
            }

            await _unitOfWork.CompleteAsync();

            return Ok(new
            {
                Message = "Order created successfully",
                OrderId = order.Id,
                TotalAmount = order.TotalAmount,
                PaymentMethod = payment.PaymentMethod,
                PaymentStatus = payment.PaymentStatus
            });

        }
        [Authorize(Roles = "Customer")]

        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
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

            var orders = await _unitOfWork.Orders
                .GetOrdersByCustomerIdAsync(customer.Id);

            var orderDtos = orders.Select(o => new MyOrderDto
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                OrderStatus = o.OrderStatus,

                Items = o.OrderItems.Select(item => new OrderItemDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()
            });

            return Ok(orderDtos);
        }
    }
}
