public interface IBookLoanRepository
{
    Task<Response<string>> AddAsync(BookLoan bookLoan);
    Task<Response<List<BookLoan>>> GetBookLoansAsync();
    Task<BookLoan> GetBookLoanJoinAsync(int bookLoanId);
    Task<Response<string>> UpdateAsync(int bookLoanId,BookLoan bookLoan);
    Task<Response<string>> DeleteAsync(int bookLoanId);
    // Task<Response<string>> ReturnBook(int bookLoanId);
}