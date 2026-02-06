using System.Net;
using Dapper;
using Microsoft.EntityFrameworkCore;

public class AuthorRepository(ApplicationDBContext dBContext) : IAuthorRepository
{
    private readonly ApplicationDBContext _context = dBContext;
    public async Task<Response<string>> AddAsync(Author author)
    {
        try
        {
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Author was added successfully");
        }
        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int authorId)
    {
        try
        {
            var author = await _context.Authors.FindAsync(authorId);
            _context.Authors.RemoveRange(author);
            await _context.SaveChangesAsync(); 
            return new Response<string>(HttpStatusCode.OK, "Author was deleted successfully");
        }
        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<Author>> GetAuthorByIdAsync(int authorId)
    {
            var res = await _context.Authors.FindAsync(authorId);
            return new Response<Author>(HttpStatusCode.OK, "The data: ", res);
    }

    public async Task<Response<List<Author>>> GetAuthorsAsync()
    {
        return new Response<List<Author>>(HttpStatusCode.OK,"ok",await _context.Authors.ToListAsync());
    }

    public async Task<Response<string>> UpdateAsync(int authorId,Author author)
    {
        try
        {
            var res = await _context.Authors.FindAsync(authorId);
            _context.Authors.Update(author);
            await _context.SaveChangesAsync();
            if (res == null)
            {
                return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
            }
            else
            {
                return new Response<string>(HttpStatusCode.OK, "Grade was updated successfully");
            }
        }
        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }    
    }
}
