using System.ComponentModel.DataAnnotations;
using LibraryApi.Validation; // Подключаем нашу новую папку

namespace LibraryApi.DTOs;

public class BookCreateDto
{
    [Required(ErrorMessage = "Название обязательно")]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Автор обязателен")]
    [MaxLength(150)]
    public string Author { get; set; } = string.Empty;

    [ValidYear] // <-- Заменили [Range] на наш атрибут
    public int Year { get; set; }

    [MaxLength(100)]
    public string Genre { get; set; } = string.Empty;

    [Required(ErrorMessage = "ISBN обязателен")]
    [MaxLength(20)]
    public string Isbn { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? CoverImageUrl { get; set; }
}