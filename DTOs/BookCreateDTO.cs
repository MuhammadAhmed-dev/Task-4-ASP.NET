// TASK 3.1 — Create BookCreateDTO
using System.ComponentModel.DataAnnotations;

public class BookCreateDTO
{
    [Required]
    [Range(1, int.MaxValue)]
    public int Id {get; set;}
    [MinLength(3)]
    public string Title { get; set; } = null!;
    [Range(1000,2026)]
    public int Year { get; set; }
    [Range(1, int.MaxValue)]
    public int PageCount { get; set; }
    [Range(1, int.MaxValue)]
    public int AuthorId { get; set; }
}