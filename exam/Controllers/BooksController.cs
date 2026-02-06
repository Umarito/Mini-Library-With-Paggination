using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class BooksController(IBookService bookService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(BookInsertDto book)
    {
        return await bookService.AddAsync(book);
    }
    [HttpPut("{bookId}")]
    public async Task<Response<string>> UpdateAsync(int bookId,BookUpdateDto book)
    {
        return await bookService.UpdateAsync(bookId,book);
    }
    [HttpDelete]
    public async Task<Response<string>> DeleteAsync(int bookId)
    {
        return await bookService.DeleteAsync(bookId);
    }
    [HttpGet]
    public async Task<Response<List<BookGetDto>>> GetBooksAsync()
    {
        return await bookService.GetBooksAsync();
    }
    
    [HttpGet("{bookId}")]
    public async Task<Response<BookGetDto>> GetBookByIdAsync(int bookId)
    {
        return await bookService.GetBookByIdAsync(bookId);
    }
}