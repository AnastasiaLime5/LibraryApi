using System.ComponentModel.DataAnnotations;
using LibraryApi.Validation; // <--- 1. Добавили подключение нашей папки

namespace LibraryApi.Models;

public class Book
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Author { get; set; } = string.Empty;

    [ValidYear] 
    public int Year { get; set; }

    [MaxLength(100)]
    public string Genre { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Isbn { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? CoverImageUrl { get; set; }

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}