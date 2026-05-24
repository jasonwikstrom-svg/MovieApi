namespace MoviesApi.DTO;

public class DirectorReadDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int BirthYear { get; set; }
    public string Nationality { get; set; } = string.Empty;
}