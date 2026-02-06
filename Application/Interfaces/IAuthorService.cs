public interface IAuthorService
{
    Task<Response<string>> AddAsync(AuthorInsertDto authorDto);
    Task<Response<List<AuthorGetDto>>> GetAuthorsAsync();
    Task<Response<AuthorGetDto>> GetAuthorByIdAsync(int authorId);
    Task<Response<string>> UpdateAsync(int authorId,AuthorUpdateDto author);
    Task<Response<string>> DeleteAsync(int authorId);
}