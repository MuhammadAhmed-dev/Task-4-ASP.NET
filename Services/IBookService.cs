// TASK 3.3 — Update IBookService: all methods use DTOs. GetAllAsync(string? author, int page, int pageSize).
public interface IBookService
{
    Task<List<BookResponseDTO>> GetAllAsync(string? author, int page, int pageSize);
    Task<BookResponseDTO> GetByIdAsync(int Id);
    Task<BookResponseDTO> CreateAsync(BookCreateDTO dto);
    Task<bool> UpdateAsync(int id,  BookUpdateDTO dto);
    Task<bool> DeleteAsync(int id);
}