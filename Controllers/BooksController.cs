using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly LibraryContext _context;

    public BooksController(LibraryContext context)
    {
        _context = context;
    }

    // GET: api/books (с пагинацией и фильтрами)
    [HttpGet]
    public async Task<ActionResult<PagedResult<BookReadDto>>> GetBooks(
        [FromQuery] string? author, [FromQuery] string? genre, [FromQuery] int? year,
        [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100; // Ограничение для безопасности

        var query = _context.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(b => b.Title.Contains(search) || b.Author.Contains(search));
        if (!string.IsNullOrWhiteSpace(author))
            query = query.Where(b => b.Author.Contains(author));
        if (!string.IsNullOrWhiteSpace(genre))
            query = query.Where(b => b.Genre == genre);
        if (year.HasValue)
            query = query.Where(b => b.Year == year.Value);

        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(b => b.Title).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(b => new BookReadDto
            {
                Id = b.Id, Title = b.Title, Author = b.Author, Year = b.Year,
                Genre = b.Genre, Isbn = b.Isbn, CoverImageUrl = b.CoverImageUrl
            }).ToListAsync();

        return Ok(new PagedResult<BookReadDto> { Items = items, TotalCount = totalCount, Page = page, PageSize = pageSize });
    }

    // GET: api/books/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookReadDto>> GetBook(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        return Ok(new BookReadDto { Id = book.Id, Title = book.Title, Author = book.Author, Year = book.Year, Genre = book.Genre, Isbn = book.Isbn, CoverImageUrl = book.CoverImageUrl });
    }

    // POST: api/books
    [HttpPost]
    public async Task<ActionResult<BookReadDto>> CreateBook([FromBody] BookCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var book = new Book { Title = dto.Title, Author = dto.Author, Year = dto.Year, Genre = dto.Genre, Isbn = dto.Isbn, CoverImageUrl = dto.CoverImageUrl };
        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        var readDto = new BookReadDto { Id = book.Id, Title = book.Title, Author = book.Author, Year = book.Year, Genre = book.Genre, Isbn = book.Isbn, CoverImageUrl = book.CoverImageUrl };
        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, readDto);
    }

    // PUT: api/books/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBook(int id, [FromBody] BookUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        book.Title = dto.Title; book.Author = dto.Author; book.Year = dto.Year;
        book.Genre = dto.Genre; book.Isbn = dto.Isbn; book.CoverImageUrl = dto.CoverImageUrl;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/books/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return NoContent();
    }


    // POST: api/books/5/loan (Выдать книгу)
    [HttpPost("{id:int}/loan")]
    public async Task<IActionResult> LoanBook(int id, [FromBody] LoanRequest request)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound("Книга не найдена");

        // Проверяем, не выдана ли книга сейчас (нет ли активной выдачи без даты возврата)
        var activeLoan = await _context.Loans
            .FirstOrDefaultAsync(l => l.BookId == id && l.ReturnDate == null);

        if (activeLoan != null)
            return BadRequest("Эта книга уже выдана другому читателю и еще не возвращена.");

        var loan = new Loan
        {
            BookId = id,
            ReaderName = request.ReaderName,
            LoanDate = DateTime.UtcNow
        };

        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();

        return Ok(new { Message = $"Книга '{book.Title}' выдана читателю {request.ReaderName}. ID выдачи: {loan.Id}" });
    }

    // POST: api/books/loan/1/return (Вернуть книгу по ID выдачи)
    [HttpPost("loan/{loanId:int}/return")]
    public async Task<IActionResult> ReturnBook(int loanId)
    {
        var loan = await _context.Loans.FindAsync(loanId);
        if (loan == null) return NotFound("Запись о выдаче не найдена");
        
        if (loan.ReturnDate != null) 
            return BadRequest("Эта книга уже была возвращена");

        loan.ReturnDate = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new { Message = $"Книга успешно возвращена. ID выдачи: {loanId}" });
    }
}

// Класс для передачи имени читателя при выдаче
public class LoanRequest
{
    public string ReaderName { get; set; } = string.Empty;
}