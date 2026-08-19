using E_Commerce_Web_API.DTOs;
using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Repositories;
using E_Commerce_Web_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public CustomersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var cust = await _unitOfWork.Customers.GetAllWithUserAsync();
            var customerDtos = cust.Select(c => new CustomerReadDto
            {
                Id = c.Id,
                FullName = c.User.FullName,
                Address = c.Address,
                Phone = c.User.PhoneNumber
            });
            return Ok(customerDtos);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _unitOfWork.Customers.GetByIdWithUserAsync(id);

            if (customer == null)
                return NotFound();

            var dto = new CustomerReadDto
            {
                Id = customer.Id,
                FullName = customer.User.FullName,
                Phone = customer.User.PhoneNumber,
                Address = customer.Address
            };

            return Ok(dto);
        }
    }
}
