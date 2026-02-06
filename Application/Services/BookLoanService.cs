using System.Net;
using AutoMapper;
public class BookLoanService(IMapper mapper,IBookLoanRepository BookLoanRepository) : IBookLoanService
{
    private readonly IBookLoanRepository _repo = BookLoanRepository;
    private readonly IMapper _mapper = mapper;
    public async Task<Response<string>> AddAsync(BookLoanInsertDto BookLoanDto)
    {
        var BookLoan = _mapper.Map<BookLoan>(BookLoanDto);
        return await _repo.AddAsync(BookLoan);
    }

    public async Task<Response<string>> DeleteAsync(int BookLoanId)
    {
        return await _repo.DeleteAsync(BookLoanId);
    }

    public async Task<BookLoan> GetBookLoanJoinAsync(int BookLoanId)
    {
        return await _repo.GetBookLoanJoinAsync(BookLoanId);
    }

    public async Task<Response<List<BookLoanGetDto>>> GetBookLoansAsync()
    {
        var BookLoans = await _repo.GetBookLoansAsync();
        return _mapper.Map<Response<List<BookLoanGetDto>>>(BookLoans);
    }

    public async Task<Response<string>> UpdateAsync(int BookLoanId,BookLoanUpdateDto BookLoan)
    {
        var bookLoan = _mapper.Map<BookLoan>(BookLoan); 
        return await _repo.UpdateAsync(BookLoanId,bookLoan);
    }

}
