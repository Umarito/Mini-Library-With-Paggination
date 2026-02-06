public interface IAuthorRepository
{
    Task<Response<string>> AddAsync(Author Author);
    Task<Response<List<Author>>> GetAuthorsAsync();
    Task<Response<Author>> GetAuthorByIdAsync(int authorId);
    Task<Response<string>> UpdateAsync(int authorId,Author author);
    Task<Response<string>> DeleteAsync(int authorId);
}