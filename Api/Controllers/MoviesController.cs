using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesApi.Data;
using MoviesApi.Data.Entities;
using MoviesApi.DTO;

namespace MoviesApi.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly AppDbContext _context;

    public MoviesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var movies = await _context.Movies
                .Include(m => m.Director)
                .Select(m => new MovieReadDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Genre = m.Genre,
                    ReleaseYear = m.ReleaseYear,
                    DurationMinutes = m.DurationMinutes,
                    DirectorName = m.Director.Name
                })
                .ToListAsync();

            return Ok(movies);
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

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var movie = await _context.Movies
                .Include(m => m.Director)
                .Where(m => m.Id == id)
                .Select(m => new MovieReadDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Genre = m.Genre,
                    ReleaseYear = m.ReleaseYear,
                    DurationMinutes = m.DurationMinutes,
                    DirectorName = m.Director.Name
                })
                .FirstOrDefaultAsync();

            if (movie == null)
                return NotFound($"Movie with id {id} not found");

            return Ok(movie);
        }

        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Something went wrong",
            });

        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(MovieCreateDto dto)
    {
        try
        {
            var directorExists = await _context.Directors.AnyAsync(d => d.Id == dto.DirectorId);
            
            if (!directorExists)
                return BadRequest($"Director with id {dto.DirectorId} not found");
            
            var movie = new MovieEntity
            {
                Title = dto.Title,
                Genre = dto.Genre,
                ReleaseYear = dto.ReleaseYear,
                DurationMinutes = dto.DurationMinutes,
                DirectorId = dto.DirectorId
            };

            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();

            var createdMovie = await _context.Movies
                .Include(m => m.Director)
                .Where(m => m.Id == movie.Id)
                .Select(m => new MovieReadDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Genre = m.Genre,
                    ReleaseYear = m.ReleaseYear,
                    DurationMinutes = m.DurationMinutes,
                    DirectorName = m.Director.Name

                })
                .FirstOrDefaultAsync();
        
            return CreatedAtAction(nameof(GetById), new { id = movie.Id }, createdMovie);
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

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, MovieUpdateDto dto)
    {
        try
        {
            var movie = await _context.Movies.FindAsync(id);
        
            if (movie == null)
                return NotFound($"Movie with id {id} not found");
            
            var directorExists = await _context.Directors.AnyAsync(d => d.Id == dto.DirectorId);
            
            if (!directorExists)
                return BadRequest($"Director with id {dto.DirectorId} not found");
        
            movie.Title = dto.Title;
            movie.Genre = dto.Genre;
            movie.ReleaseYear = dto.ReleaseYear;
            movie.DurationMinutes = dto.DurationMinutes;
            movie.DirectorId = dto.DirectorId;
        
            await  _context.SaveChangesAsync();
            return NoContent();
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

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
                return NotFound();

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return NoContent();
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