namespace BlazorApp3.ApiRequest.Model;

public class MovieDataShort
{
    public int Id { get; set; }
    public int? GenreId { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Genre { get; set; } = null!;
    public DateTime ReleaseDate { get; set; }
    public decimal Rating { get; set; }
    public string? PosterUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class MovieUpsertRequest
{
    public int Id { get; set; }
    public int? GenreId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; } = DateTime.Today;
    public decimal Rating { get; set; }
    public string? PosterUrl { get; set; }
}

public class MovieData
{
    public MovieDataContainer data { get; set; } = new();
}

public class MovieDataContainer
{
    public List<MovieDataShort> movies { get; set; } = [];
}

public class GenreDataShort
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class GenreData
{
    public GenreDataContainer data { get; set; } = new();
}

public class GenreDataContainer
{
    public List<GenreDataShort> genres { get; set; } = [];
}
