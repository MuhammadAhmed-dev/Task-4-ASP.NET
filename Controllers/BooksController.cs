using Microsoft.AspNetCore.Mvc;

// receives HTTP requests
// calls the service
// returns response (JSON)


[ApiController]
// creating a route for the controller
[Route("api/[controller]")]
public class BooksController : ControllerBase //ControllerBase --> base class for API controllers provide with API features like ok(), NotFound() etc
{
    private readonly IBookService _bookService; //Dependency Injection
    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }
    // GET: api/books  --------working
    [HttpGet]
    public async Task<IActionResult> GetAll(string? author, int page=1, int pageSize=10)  
    //IActionResult --> “I will return an HTTP response result” returns status code
    //IActionResult<T> --> “I will return an HTTP response result with data of type T”
    {                                          
        var books = await _bookService.GetAllAsync(author, page, pageSize);
        return Ok(books);
    }


    // GET api/books/5  --------working
    [HttpGet("{Id}")]
    public async Task<IActionResult> GetById(int Id)
    {
        var book = await _bookService.GetByIdAsync(Id);
        return Ok(book);
    }


    // POST api/books --------working
    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody]BookCreateDTO dto)
    {
        var books = await _bookService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById),new {Id = books.Id}, books);
    }

    
    // PUT api/books/5
    [HttpPut("{Id}")]
    public async Task<IActionResult> UpdateAsync(int Id, BookUpdateDTO dto)
    {
        var books = await _bookService.UpdateAsync(Id, dto);
         if (!books)
            return NotFound();
        return NoContent();
    }
    // DELETE api/books/5
    [HttpDelete("{Id}")]
    public async Task<IActionResult> DeleteAsync(int Id)
    {
        var books = await _bookService.DeleteAsync(Id);
         if (!books)
            return NotFound();
        return NoContent();
    }
}