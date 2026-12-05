namespace LibraryApi.DTOs;

public class BookReadDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Genre { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
}