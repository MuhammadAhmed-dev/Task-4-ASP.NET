using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<BookTag> BookTags => Set<BookTag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BookTag>()
        .HasKey(bt => new { bt.BookId, bt.TagId });

        modelBuilder.Entity<Author>()
        .HasData(
            new Author{Id=1, Name="Muhammad Ahmed"},
            new Author{Id=2, Name="Shahzain Adil"},
            new Author{Id=3, Name="Hassan"}
        );
 
        modelBuilder.Entity<Book>()
        .HasData(
            new Book{Id=1, Title="Harry Potter Book 1", PageCount=114, Year=2001, AuthorId=1},
            new Book{Id=2, Title="Harry Potter Book 2", PageCount=119, Year=2002, AuthorId=2},
            new Book{Id=3, Title="Harry Potter Book 3", PageCount=155, Year=2003, AuthorId=2},
            new Book{Id=4, Title="Harry Potter Book 4", PageCount=174, Year=2004, AuthorId=1},
            new Book{Id=5, Title="Harry Potter Book 5", PageCount=148, Year=2005, AuthorId=1},
            new Book{Id=6, Title="Harry Potter Book 6", PageCount=503, Year=2006, AuthorId=3},
            new Book{Id=7, Title="Harry Potter Book 7", PageCount=184, Year=2007, AuthorId=2},
            new Book{Id=8, Title="Harry Potter Book 8", PageCount=167, Year=2008, AuthorId=3}
        );

        modelBuilder.Entity<Tag>()
        .HasData(
            new Tag{Id=1,Name="SciFi"},
            new Tag{Id=2,Name="Thriller"},
            new Tag{Id=3,Name="Comedy"},
            new Tag{Id=4,Name="Crime"}
        );

        modelBuilder.Entity<BookTag>()
        .HasData(
           new BookTag{BookId=1, TagId=4},
           new BookTag{BookId=1, TagId=2},
           new BookTag{BookId=5, TagId=4},
           new BookTag{BookId=6, TagId=3},
           new BookTag{BookId=4, TagId=1},
           new BookTag{BookId=8, TagId=2}
        );
    }
}