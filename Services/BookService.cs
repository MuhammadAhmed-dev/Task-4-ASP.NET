// TASK 3.4 — Update BookService: use mapper. Add filter by author + pagination (Skip/Take).
// Make BookService cleaner. Don't manually convert books anymore. Use the mapper. 
// Also allow users to search books by author and don't return all books at once. Give them small pages."
using Microsoft.EntityFrameworkCore;

public class BookService : IBookService
{
    private readonly AppDbContext _context;
    public BookService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<BookResponseDTO>> GetAllAsync(string? author, int page, int pageSize)
    {
        var query = _context.Books
                    .Include(b => b.Author)
                    .OrderBy(b=>b.Id)
                    .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(author))
        {
            query = query.Where(b => b.Author.Name.Contains(author));
        }
        var results = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return results.Select(BookMapper.ToResponse).ToList();
    }

    public async Task<BookResponseDTO> GetByIdAsync(int Id)
    {
        var book = await _context.Books
                    .AsNoTracking()
                    .Include(b => b.Author)
                    .FirstOrDefaultAsync(b => b.Id == Id);
        if (book == null)
        {
            throw new BookNotFoundException(Id);
        }
        return BookMapper.ToResponse(book);
    }
    public async Task<BookResponseDTO> CreateAsync(BookCreateDTO dto)
    {
        var book = BookMapper.ToEntity(dto);
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        book.Author = (await _context.Authors.FindAsync(book.AuthorId))!;
        return BookMapper.ToResponse(book);
    }

    // You use Entity when you want to modify data in memory / database
    // You use DTO when you talk to outside world (API response/request)
    public async Task<bool> UpdateAsync(int id, BookUpdateDTO dto)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book == null)
        {
            throw new BookNotFoundException(id);
        }
        BookMapper.ApplyUpdate(book, dto);
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book == null)
        {
            throw new BookNotFoundException(id);
        }
        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return true;
    }
}
// check it and run 
