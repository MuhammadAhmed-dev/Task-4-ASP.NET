// TASK 3.2 — Create static BookMapper: ToEntity(), ApplyUpdate(), ToResponse(). No AutoMapper.
public static class BookMapper
{
    // CREATE DTO → ENTITY
    public static Book ToEntity(BookCreateDTO dto)
    {
        return new Book
        {
            Title = dto.Title,
            Year = dto.Year,
            PageCount = dto.PageCount,
            AuthorId = dto.AuthorId
        };
    }

    // UPDATE DTO → EXISTING ENTITY
    public static void ApplyUpdate(Book book, BookUpdateDTO dto)
    {
        book.Id = dto.Id;
        book.Title = dto.Title;
        book.Year = dto.Year;
        book.PageCount = dto.PageCount;
        book.AuthorId = dto.AuthorId;
    }

    // ENTITY → RESPONSE DTO
    public static BookResponseDTO ToResponse(Book book)
    {
        return new BookResponseDTO
        {
            Id = book.Id,
            Title = book.Title,
            Year = book.Year,
            PageCount = book.PageCount,
            AuthorId = book.AuthorId,
            AuthorName = book.Author.Name
        };
    }
}