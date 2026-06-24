public class InMemoryStore
{
    public static List<Author> author = new List<Author>();
    public static List<Book> book = new List<Book>();
    public static List<Tag> tag = new List<Tag>();
    public static List<BookTag> booktag = new List<BookTag>();

    static InMemoryStore()
    {
        author.AddRange(new[]
        {
            new Author{Id=1, Name="Muhammad Ahmed"},
            new Author{Id=2, Name="Shahzain Adil"},
            new Author{Id=3, Name="Hassan"}
        });
        book.AddRange(new[]
        {
            new Book{Id=1, Title="Harry Potter Book 1", PageCount=114, Year=2001, AuthorId=1},
            new Book{Id=2, Title="Harry Potter Book 2", PageCount=119, Year=2002, AuthorId=2},
            new Book{Id=3, Title="Harry Potter Book 3", PageCount=155, Year=2003, AuthorId=2},
            new Book{Id=4, Title="Harry Potter Book 4", PageCount=174, Year=2004, AuthorId=1},
            new Book{Id=5, Title="Harry Potter Book 5", PageCount=148, Year=2005, AuthorId=1},
            new Book{Id=6, Title="Harry Potter Book 6", PageCount=503, Year=2006, AuthorId=3},
            new Book{Id=7, Title="Harry Potter Book 7", PageCount=184, Year=2007, AuthorId=2},
            new Book{Id=8, Title="Harry Potter Book 8", PageCount=167, Year=2008, AuthorId=3},
        });
        tag.AddRange(new[]
        {
            new Tag{Id=1,Name="SciFi"},
            new Tag{Id=2,Name="Thriller"},
            new Tag{Id=3,Name="Comedy"},
            new Tag{Id=4,Name="Crime"}
        });
        booktag.AddRange(new[]
        {
           new BookTag{BookId=1, TagId=4},
           new BookTag{BookId=1, TagId=2},
           new BookTag{BookId=5, TagId=4},
           new BookTag{BookId=6, TagId=3},
           new BookTag{BookId=4, TagId=1},
           new BookTag{BookId=8, TagId=2},
        });

    }
}