using System.Net;
using AutoMapper;
public class AuthorService(IMapper mapper,IAuthorRepository authorRepository) : IAuthorService
{
    private readonly IAuthorRepository _repo = authorRepository;
    private readonly IMapper _mapper = mapper;
    public async Task<Response<string>> AddAsync(AuthorInsertDto authorDto)
    {
        var author = _mapper.Map<Author>(authorDto);
        return await _repo.AddAsync(author);
    }

    public async Task<Response<string>> DeleteAsync(int authorId)
    {
        return await _repo.DeleteAsync(authorId);
    }

    public async Task<Response<AuthorGetDto>> GetAuthorByIdAsync(int authorId)
    {
        var Author = await _repo.GetAuthorByIdAsync(authorId);
        return _mapper.Map<Response<AuthorGetDto>>(Author);
    }

    public async Task<Response<List<AuthorGetDto>>> GetAuthorsAsync()
    {
        var Authors = await _repo.GetAuthorsAsync();
        return _mapper.Map<Response<List<AuthorGetDto>>>(Authors);
    }

    public async Task<Response<string>> UpdateAsync(int authorId,AuthorUpdateDto author)
    {
        var Author = _mapper.Map<Author>(author); 
        return await _repo.UpdateAsync(authorId,Author);
    }
}
