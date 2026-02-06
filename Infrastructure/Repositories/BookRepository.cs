using System.Net;
using Dapper;
using Microsoft.EntityFrameworkCore;
using WebApi.DTOs;
using WebApi.Filters;
using WebApi.Responses;

public class BookRepository(ApplicationDBContext dBContext) : IBookRepository
{
    private readonly ApplicationDBContext _context = dBContext;
    public async Task<Response<string>> AddAsync(Book book)
    {
        try
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Book was added successfully");
        }
        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int bookId)
    {
        try
        {
            var Book = await _context.Books.FindAsync(bookId);
            _context.Books.RemoveRange(Book);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Book was deleted successfully");
        }
        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<Book>> GetBookByIdAsync(int bookId)
    {
            var res = await _context.Books.FindAsync(bookId);
            return new Response<Book>(HttpStatusCode.OK, "The data: ", res);
    }

    public async Task<PagedResult<Book>> GetBooks(BookFilter filter, PagedQuery pagedQuery)
    {
        IQueryable<Book> query = _context.Books.AsNoTracking();
           if (filter.Title != null)
           {
               query = query.Where(x=>x.Title==filter.Title);
           }
            if (filter.PublishedYear > 0)
            {
                query = query.Where(x=>x.PublishedYear==filter.PublishedYear);
            }

            var total = await query.CountAsync();

            if (pagedQuery.Page != 0 & pagedQuery.PageSize!=0)
            {
                query = query.Skip((pagedQuery.Page-1)*pagedQuery.PageSize).Take(pagedQuery.PageSize); 
            }

            var books = query.ToList();

            var response = new PagedResult<Book>()
            {
                Items = books,
                Page = pagedQuery.Page,
                PageSize = pagedQuery.PageSize,
                TotalCount = total,
                TotalPages = total/pagedQuery.PageSize
            };
            
            return response;
    }

    public async Task<Response<string>> UpdateAsync(int bookId,Book book)
    {
        try
        {
            var book1 = await _context.Books.FindAsync(bookId);
            _context.Update(book);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Book was updated successfully");
        }
        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }    
    }
}
