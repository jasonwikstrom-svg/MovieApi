using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesApi.Data;
using MoviesApi.Data.Entities;
using MoviesApi.DTO;

namespace MoviesApi.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class DirectorsController : ControllerBase
{
    private readonly AppDbContext _context;
    
    public DirectorsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var directors = await _context.Directors
                .Select(d => new DirectorReadDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    BirthYear = d.BirthYear,
                    Nationality = d.Nationality,
                })
                .ToListAsync();

            return Ok(directors);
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
            var director = await _context.Directors
                .Where(d => d.Id == id)
                .Select(d => new DirectorReadDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    BirthYear = d.BirthYear,
                    Nationality = d.Nationality
                })
                .FirstOrDefaultAsync();

            if (director == null)
                return NotFound($"Director with id {id} not found");

            return Ok(director);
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
    public async Task<IActionResult> Create(DirectorCreateDto dto)
    {
        try
        {
            if (string.IsNullOrEmpty(dto.Name))
                return BadRequest("Director name is required");
            
            var director = new DirectorEntity
            {
                Name = dto.Name,
                BirthYear = dto.BirthYear,
                Nationality = dto.Nationality
            };

            _context.Directors.Add(director);
            await  _context.SaveChangesAsync();

            var createdDirector = new DirectorReadDto
            {
                Id = director.Id,
                Name = director.Name,
                BirthYear = dto.BirthYear,
                Nationality = dto.Nationality
            };
        
            return CreatedAtAction(nameof(GetById), new { id = director.Id }, createdDirector);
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
    public async Task<IActionResult> Update(int id, DirectorUpdateDto dto)
    {
        try
        {
            var director = await _context.Directors.FindAsync(id);

            if (director == null)
                return NotFound($"Director with id {id} not found");

            director.Name = dto.Name;
            director.BirthYear = dto.BirthYear;
            director.Nationality = dto.Nationality;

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
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var director = await _context.Directors
                .Include(d => d.Movies)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (director == null)
                return NotFound($"Director with id {id} not found");

            _context.Directors.Remove(director);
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