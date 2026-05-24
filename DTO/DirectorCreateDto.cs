using System.ComponentModel.DataAnnotations;

namespace MoviesApi.DTO;

public class DirectorCreateDto
{
    [Required]
    public string Name { get; set; } =  string.Empty;
    
    [Range(1900, 2100)]
    public int BirthYear { get; set; }
    
    [Required]
    public string Nationality { get; set; } = string.Empty;
}