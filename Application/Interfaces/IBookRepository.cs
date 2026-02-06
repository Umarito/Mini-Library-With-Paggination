using WebApi.DTOs;
using WebApi.Filters;
using WebApi.Responses;

public interface IBookRepository
{
    Task<Response<string>> AddAsync(Book Book);
    Task<PagedResult<Book>> GetBooks(BookFilter filter, PagedQuery pagedQuery);
    Task<Response<Book>> GetBookByIdAsync(int bookId);
    Task<Response<string>> UpdateAsync(int bookId,Book book);
    Task<Response<string>> DeleteAsync(int bookId);
}