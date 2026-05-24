using System.ComponentModel.DataAnnotations;

namespace MoviesApi.DTO;

public class MovieCreateDto
{
    [Required]
    public string Title { get; set; } =  string.Empty;
    
    [Required]
    public string Genre { get; set; } = string.Empty;
    
    [Range(1900, 2100)]
    public int ReleaseYear { get; set; }
    
    [Range(1, 500)]
    public int DurationMinutes { get; set; }
    
    [Required]
    public int DirectorId { get; set; }
}