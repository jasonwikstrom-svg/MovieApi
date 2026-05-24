namespace MoviesApi.Data.Entities;

public class ReviewEntity
{
    public int Id { get; set; }
    public string ReviewerName { get; set; } = String.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = String.Empty;
    
    public int MovieId { get; set; }
    public MovieEntity Movie { get; set; } = null!;
}