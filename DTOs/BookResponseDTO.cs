/// , BookResponseDTO (record + init)
public record class BookResponseDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public int Year { get; set; }
    public int PageCount { get; set; }

    public int AuthorId { get; init; }
    public string AuthorName { get; set; } = null!;
}