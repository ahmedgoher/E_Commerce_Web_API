using E_Commerce_Web_API.DTOs;
using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Repositories;
using E_Commerce_Web_API.Service;
using E_Commerce_Web_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public ProductsController(
            IUnitOfWork unitOfWork,
            ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        // GET: api/products/filter?searchTerm=phone&minPrice=1000
        [HttpGet("filter")]
        public async Task<IActionResult> GetFilteredProducts(
            [FromQuery] string? searchTerm,
            [FromQuery] int? categoryId,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var products = await _unitOfWork.Products.GetFilteredProductsAsync(
    searchTerm,
    categoryId,
    minPrice,
    maxPrice,
    pageNumber,
    pageSize);

            var result = products.Items.Select(p => new ProductDisplayDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                StockQuantity = p.StockQuantity,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name
            });

            return Ok(new
            {
                products.PageNumber,
                products.PageSize,
                products.TotalItems,
                products.TotalPages,
                Items = result
            });
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _unitOfWork.Products.GetByIdWithCategoryAsync(id);

            if (product == null)
                return NotFound(new { Message = "المنتج غير موجود" });

            var result = new ProductDetailsDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name
            };

            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllproductwithcate()
        {
            var products = await _unitOfWork.Products.GetAllWithCategoryAsync();
            var productaddDto = products.Select(p=>new ProductReadDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name

            });
            return Ok(productaddDto);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddProduct([FromForm] ProductAddDto product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string? imageUrl = null;

            if (product.Image != null)
            {
                imageUrl = await _cloudinaryService.UploadImageAsync(product.Image);
            }

            var productEntity = new Product
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CategoryId = product.CategoryId,
                ImageUrl = imageUrl
            };

            await _unitOfWork.Products.AddAsync(productEntity);

            await _unitOfWork.CompleteAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = productEntity.Id },
                productEntity
            );

        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound(new { Message = "المنتج غير موجود" });
            }

            // حذف الصورة من Cloudinary
            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                await _cloudinaryService.DeleteImageAsync(product.ImageUrl);
            }

            // حذف المنتج من Database
            _unitOfWork.Products.Delete(product);

            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(
    int id,
    [FromForm] ProductAddDto model)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound(new { Message = "المنتج غير موجود" });
            }

            product.Name = string.IsNullOrEmpty(model.Name)
                ? product.Name
                : model.Name;

            product.Description = string.IsNullOrEmpty(model.Description)
                ? product.Description
                : model.Description;

            product.Price = model.Price;
            product.StockQuantity = model.StockQuantity;
            product.CategoryId = model.CategoryId;

            // لو المستخدم رفع صورة جديدة
            if (model.Image != null)
            {
                // نحذف الصورة القديمة
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    await _cloudinaryService.DeleteImageAsync(product.ImageUrl);
                }

                // نرفع الصورة الجديدة
                var newImageUrl =
                    await _cloudinaryService.UploadImageAsync(model.Image);

                product.ImageUrl = newImageUrl;
            }

            _unitOfWork.Products.Update(product);

            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
    }
}
