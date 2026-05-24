using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesApi.Data;
using MoviesApi.Data.Entities;
using MoviesApi.DTO;

namespace MoviesApi.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _context;
    
    public ReviewsController(AppDbContext context)
    {
        _context = context;
    }
    
    [HttpGet("movie/{movieId}")]
    public async Task<IActionResult> GetReviewsForMovie(int movieId)
    {
        try
        {
            var movieExists = await _context.Movies.AnyAsync(m => m.Id == movieId);

            if (!movieExists)
                return NotFound($"Movie with ID {movieId} not found.");

            var reviews = await _context.Reviews
                .Where(r => r.MovieId == movieId)
                .Select(r => new ReviewReadDto
                {
                    Id = r.Id,
                    ReviewerName = r.ReviewerName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    MovieId = r.MovieId
                })
                .ToListAsync();
        
            return Ok(reviews);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Something went wrong",
                error = ex.Message
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var reviews = await _context.Reviews
                .Select(r => new ReviewReadDto
                {
                    Id = r.Id,
                    ReviewerName = r.ReviewerName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    MovieId = r.MovieId
                })
                .ToListAsync();

            return Ok(reviews);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Something went wrong",
                error = ex.Message
            });
        }
        
    }

    [HttpPost]
    public async Task<IActionResult> CreateReview(int movieId, ReviewCreateDto dto)
    {
        try
        {
            var movieExist = await _context.Movies.AnyAsync(m => m.Id == movieId);

            if (!movieExist)
                return NotFound($"Movie with ID {movieId} not found.");
            
            if (dto.Rating < 1 || dto.Rating > 10)
                return BadRequest("Rating must be between 1 and 10.");  

            var review = new ReviewEntity
            {
                ReviewerName = dto.ReviewerName,
                Rating = dto.Rating,
                Comment = dto.Comment,
                MovieId = movieId
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            var createdReview = new ReviewReadDto
            {
                Id = review.Id,
                ReviewerName = review.ReviewerName,
                Rating = review.Rating,
                Comment = review.Comment,
                MovieId = review.MovieId
            };

            return CreatedAtAction(nameof(GetReviewsForMovie), new { movieId = movieId }, createdReview);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Something went wrong",
                error = ex.Message
            });
        }
    }
}