using System.ComponentModel.DataAnnotations;

namespace MoviesApi.DTO;

public class ReviewCreateDto
{
    [Required]
    public string ReviewerName { get; set; } = string.Empty;
    
    [Range(1, 5)]
    public int Rating { get; set; }
    
    [Required]
    public string Comment  { get; set; } = string.Empty;
}