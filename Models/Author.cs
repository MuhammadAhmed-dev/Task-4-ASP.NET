public class Author
{
    public int Id { get; set; } //primary key
    required public string Name { get; set; }
    // ICollection is used instead of List to keep it flexible (any collection type can be used, not just List)
    // Yes public List<Book> book {get; set;} would have given the same result but we would be stuck with list and cant convert to other Collection types
    // such as Hashset or EF Core internal using ICollection allows us to perform this shift.
    public ICollection<Book> book { get; set; } = new List<Book>();
}