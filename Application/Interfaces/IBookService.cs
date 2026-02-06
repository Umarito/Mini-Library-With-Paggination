using WebApi.DTOs;
using WebApi.Filters;
using WebApi.Responses;

public interface IBookService
{
    Task<Response<string>> AddAsync(BookInsertDto bookDto);
    Task<PagedResult<Book>> GetBooks(BookFilter filter, PagedQuery pagedQuery);
    Task<Response<BookGetDto>> GetBookByIdAsync(int bookId);
    Task<Response<string>> UpdateAsync(int bookId,BookUpdateDto book);
    Task<Response<string>> DeleteAsync(int bookId);
}