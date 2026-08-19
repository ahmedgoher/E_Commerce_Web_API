using E_Commerce_Web_API.DTOs;
using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public CategoriesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();

            var categoriesDtos = categories.Select(c => new CategoryReadDto
            {
                Id = c.Id,
                Name = c.Name
            });

            return Ok(categoriesDtos);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetbyId(int id) 
        {
            var category=await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null) 
            {
                return NotFound();
            }
            var categoriesDtos = new CategoryReadDto { 
            Id= category.Id,
            Name= category.Name
            };
            return Ok(categoriesDtos);
        }
        [Authorize(Roles = "Admin")]

        [HttpPost]
        public async Task<IActionResult> AddCate(CategoryCreateDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var category = new Category
            {
                Name = model.Name
            };
            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.CompleteAsync();
            return CreatedAtAction(nameof(GetbyId), new {id= category.Id} , category);
        }
        [Authorize(Roles = "Admin")]

        [HttpPut("{id:int}")]
        public async Task<IActionResult> EditCate(int id,CategoryCreateDto model)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            category.Name = model.Name;

            _unitOfWork.Categories.Update(category);
            await _unitOfWork.CompleteAsync();
            return CreatedAtAction(nameof(GetbyId), new {id= category.Id} , category);
        }
        [Authorize(Roles = "Admin")]

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var cate=await _unitOfWork.Categories.GetByIdAsync(id);
            if (cate == null)
            {
                return BadRequest(ModelState);
            }
            _unitOfWork.Categories.Delete(cate);
            await _unitOfWork.CompleteAsync();
            return NoContent();
        }
    }
}
