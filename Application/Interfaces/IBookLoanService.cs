public interface IBookLoanService
{
    Task<Response<string>> AddAsync(BookLoanInsertDto bookLoan);
    Task<Response<List<BookLoanGetDto>>> GetBookLoansAsync();
    Task<BookLoan> GetBookLoanJoinAsync(int bookLoanId);
    Task<Response<string>> UpdateAsync(int bookLoanId,BookLoanUpdateDto bookLoan);
    Task<Response<string>> DeleteAsync(int bookLoanId);
    // Task<Response<string>> ReturnBook(int bookLoanId);
}