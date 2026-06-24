public class Book
{
    public int Id { get; set; }
    required public string Title { get; set; }
    public int Year { get; set; }
    public int PageCount { get; set; }
    //Foreign Key
    public int AuthorId { get; set; }
    //navigation property in C#
    public Author Author { get; set; } = null!;
     //EF Core naming convention: propoerty + id --> Column name, how to define foreign relation in .NET core--Task Done
     //the '!' after null means that "trust me I know its not null datatype but when the code will run there will be some value in it"
}