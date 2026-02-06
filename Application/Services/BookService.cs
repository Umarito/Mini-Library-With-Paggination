using System.Net;
using AutoMapper;
using WebApi.DTOs;
using WebApi.Filters;
using WebApi.Responses;
public class BookService(IMapper mapper,IBookRepository BookRepository) : IBookService
{
    private readonly IBookRepository _repo = BookRepository;
    private readonly IMapper _mapper = mapper;
    public async Task<Response<string>> AddAsync(BookInsertDto BookDto)
    {
        var Book = _mapper.Map<Book>(BookDto);
        return await _repo.AddAsync(Book);
    }

    public async Task<Response<string>> DeleteAsync(int BookId)
    {
        return await _repo.DeleteAsync(BookId);
    }

    public async Task<Response<BookGetDto>> GetBookByIdAsync(int bookId)
    {
        var book = await _repo.GetBookByIdAsync(bookId);
        return _mapper.Map<Response<BookGetDto>>(book);
    }

    public async Task<PagedResult<Book>> GetBooks(BookFilter filter, PagedQuery pagedQuery)
    {
        return await _repo.GetBooks(filter,pagedQuery);
    }

    public async Task<Response<string>> UpdateAsync(int BookId,BookUpdateDto Book)
    {
        var book = _mapper.Map<Book>(Book); 
        return await _repo.UpdateAsync(BookId,book);
    }
}
