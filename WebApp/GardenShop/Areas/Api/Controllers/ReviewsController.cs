using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GardenShop.Data;
using GardenShop.Models;
using System.Security.Claims;

namespace GardenShop.Areas.Api.Controllers;

[Authorize]
public class ReviewsController : BaseApiController
{
    private readonly ApplicationDbContext _context;

    public ReviewsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Reviews/Product/5
    [HttpGet("product/{productId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<Review>>> GetProductReviews(int productId)
    {
        return await _context.Reviews
            .Include(r => r.User)
            .Where(r => r.ProductId == productId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    // GET: api/Reviews/User
    [HttpGet("user")]
    public async Task<ActionResult<IEnumerable<Review>>> GetUserReviews()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return await _context.Reviews
            .Include(r => r.Product)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    // POST: api/Reviews
    [HttpPost]
    public async Task<ActionResult<Review>> CreateReview(Review review)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        review.UserId = userId;
        review.CreatedAt = DateTime.UtcNow;

        // Проверяем, существует ли уже отзыв от этого пользователя
        var existingReview = await _context.Reviews
            .FirstOrDefaultAsync(r => r.UserId == userId && r.ProductId == review.ProductId);

        if (existingReview != null)
        {
            return BadRequest("You have already reviewed this product");
        }

        // Проверяем, покупал ли пользователь этот товар
        var hasPurchased = await _context.Orders
            .AnyAsync(o => o.UserId == userId && 
                          o.OrderItems.Any(oi => oi.ProductId == review.ProductId));

        if (!hasPurchased)
        {
            return BadRequest("You can only review products you have purchased");
        }

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProductReviews), new { productId = review.ProductId }, review);
    }

    // PUT: api/Reviews/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateReview(int id, Review review)
    {
        if (id != review.Id)
        {
            return BadRequest();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var existingReview = await _context.Reviews.FindAsync(id);

        if (existingReview == null)
        {
            return NotFound();
        }

        if (existingReview.UserId != userId)
        {
            return Forbid();
        }

        existingReview.Rating = review.Rating;
        existingReview.Comment = review.Comment;
        existingReview.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ReviewExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // DELETE: api/Reviews/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var review = await _context.Reviews
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (review == null)
        {
            return NotFound();
        }

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ReviewExists(int id)
    {
        return _context.Reviews.Any(e => e.Id == id);
    }
} 