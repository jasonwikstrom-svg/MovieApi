namespace MoviesApi.DTO;

public class ReviewReadDto
{
    public int Id { get; set; }
    public string ReviewerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public int MovieId { get; set; }
}