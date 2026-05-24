namespace MoviesApi.Data.Entities;

public class DirectorEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public int BirthYear { get; set; }
    public string Nationality { get; set; } = String.Empty;

    public List<MovieEntity> Movies { get; set; } = new();

}