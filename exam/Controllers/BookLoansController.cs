using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class BookLoansController(IBookLoanService bookLoanService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(BookLoanInsertDto bookLoan)
    {
        return await bookLoanService.AddAsync(bookLoan);
    }
    [HttpPut("{bookLoanId}")]
    public async Task<Response<string>> UpdateAsync(int bookLoanId,BookLoanUpdateDto bookLoan)
    {
        return await bookLoanService.UpdateAsync(bookLoanId,bookLoan);
    }
    [HttpDelete]
    public async Task<Response<string>> DeleteAsync(int bookLoanId)
    {
        return await bookLoanService.DeleteAsync(bookLoanId);
    }
    [HttpGet]
    public async Task<Response<List<BookLoanGetDto>>> GetBookLoansAsync()
    {
        return await bookLoanService.GetBookLoansAsync();
    }
    
    [HttpGet("{bookLoanId}")]
    public async Task<BookLoan> GetBookLoanJoinAsync(int bookLoanId)
    {
        return await bookLoanService.GetBookLoanJoinAsync(bookLoanId);
    }
    // [HttpPatch("{bookId}")]
    // public async Task<Response<string>> ReturnBook(int bookId)
    // {
    //     return await bookLoanService.ReturnBook(bookId);
    // }
}