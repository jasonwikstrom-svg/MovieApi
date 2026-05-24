using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MoviesApi.Data.Entities;

public class MovieEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = String.Empty;
    public string Genre { get; set; } = String.Empty;
    public int ReleaseYear { get; set; }
    public int DurationMinutes { get; set; }
    
    public int DirectorId { get; set; }
    public DirectorEntity Director { get; set; } = null!;
    
    public List<ReviewEntity> Reviews { get; set; } = new();
}