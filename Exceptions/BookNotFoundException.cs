public class BookNotFoundException : Exception
{
    public BookNotFoundException(int id) : base($"Book with ID {id} was not found.")
    {
        //Currntly we are just passing the message in the terminal
    }
}