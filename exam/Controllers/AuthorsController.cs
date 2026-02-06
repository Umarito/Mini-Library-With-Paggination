using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController(IAuthorService authorService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(AuthorInsertDto author)
    {
        return await authorService.AddAsync(author);
    }
    [HttpPut("{authorId}")]
    public async Task<Response<string>> UpdateAsync(int authorId,AuthorUpdateDto author)
    {
        return await authorService.UpdateAsync(authorId,author);
    }
    [HttpDelete("{authorId}")]
    public async Task<Response<string>> DeleteAsync(int authorId)
    {
        return await authorService.DeleteAsync(authorId);
    }
    [HttpGet]
    public async Task<Response<List<AuthorGetDto>>> GetAuthorsAsync()
    {
        return await authorService.GetAuthorsAsync();
    }
    
    [HttpGet("{authorId}")]
    public async Task<Response<AuthorGetDto>> GetAuthorByIdAsync(int authorId)
    {
        return await authorService.GetAuthorByIdAsync(authorId);
    }
}