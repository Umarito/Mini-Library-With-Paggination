using System.Net;
using Dapper;
using Microsoft.EntityFrameworkCore;
public class BookLoanRepository(ApplicationDBContext dBContext) : IBookLoanRepository
{
    private readonly ApplicationDBContext _context = dBContext;
    public async Task<Response<string>> AddAsync(BookLoan bookLoan)
    {
        try
        {
            _context.BookLoans.Add(bookLoan);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Book Loan was added successfully");
        }
        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int bookLoanId)
    {
        try
        {
            var BookLoan = await _context.BookLoans.FindAsync(bookLoanId);
            _context.BookLoans.RemoveRange(BookLoan);
            await _context.SaveChangesAsync(); 
            return new Response<string>(HttpStatusCode.OK, "Book Loan was deleted successfully");
        }
        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<BookLoan> GetBookLoanJoinAsync(int bookLoanId)
    {
        return await _context.BookLoans.Include(b => b.BookId).Include(u => u.UserId).FirstOrDefaultAsync(bl => bl.Id == bookLoanId);
    }

    public async Task<Response<List<BookLoan>>> GetBookLoansAsync()
    {
        var res = await _context.BookLoans.ToListAsync();
        return new Response<List<BookLoan>>(HttpStatusCode.OK,"ok",res); 
    }

    public async Task<Response<string>> UpdateAsync(int bookLoanId,BookLoan bookLoan)
    {
        try
        {
            var bookLoan1 = await _context.BookLoans.FindAsync(bookLoanId);
            _context.Update(bookLoan);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Book Loan was updated successfully");
        }
        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }    
    }
    // public async Task<Response<string>> ReturnBook(int bookLoanId)
    // {
    //     try
    //     {
    //         var conn = context.Connection();
    //         var query = "update book_loans set return_date = NOW() where id = @id";
    //         var res = await conn.ExecuteAsync(query,new{id = bookLoanId});
    //         return res ==0
    //             ?new Response<string>(HttpStatusCode.InternalServerError, "Book wasn't returned")
    //             :new Response<string>(HttpStatusCode.OK, "Book returned successfully");
    //     }
    //     catch(Exception ex)
    //     {
    //         System.Console.WriteLine(ex);
    //         return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
    //     }
    // }
}
