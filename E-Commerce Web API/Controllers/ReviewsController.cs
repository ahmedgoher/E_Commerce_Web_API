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
    public class ReviewsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("/api/products/{productId}/reviews")]
        public async Task<IActionResult> GetProductReviews(int productId)
        {
            var reviews = await _unitOfWork.Reviews
                .GetByProductIdAsync(productId);

            var reviewDtos = reviews.Select(r => new ReviewReadDto
            {
                Id = r.Id,
                Comment = r.Comment,
                Rating = r.Rating,
                ReviewDate = r.ReviewDate,
                UserName = r.User.FullName
            });

            return Ok(reviewDtos);
        }
        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<IActionResult> AddReview(
    int productId,
    ReviewAddDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //var userId = "3c23247e-dd32-4ea7-8940-a7b4c44a76b1";

            if (userId == null)
            {
                return Unauthorized();
            }

            var product = await _unitOfWork.Products.GetByIdAsync(productId);

            if (product == null)
            {
                return NotFound("Product not found");
            }
            var alreadyReviewed = await _unitOfWork.Reviews
        .ExistsAsync(productId, userId);

            if (alreadyReviewed)
            {
                return BadRequest("You have already reviewed this product");
            }

            var review = new Review
            {
                ProductId = productId,
                UserId = userId,
                Rating = model.Rating,
                Comment = model.Comment,
                ReviewDate = DateTime.Now
            };

            await _unitOfWork.Reviews.AddAsync(review);
            await _unitOfWork.CompleteAsync();

            return Ok("Review added successfully");
        }
        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _unitOfWork.Reviews.GetByIdAsync(id);

            if (review == null)
            {
                return NotFound("Review not found");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //var userId = "3c23247e-dd32-4ea7-8940-a7b4c44a76b1";

            if (userId == null)
            {
                return Unauthorized();
            }

            var role = User.FindFirstValue(ClaimTypes.Role);

            // لو مش Admin ومش صاحب الـ Review
            if (role != "Admin" && review.UserId != userId)
            {
                return Forbid();
            }

            _unitOfWork.Reviews.Delete(review);

            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
    }
}
