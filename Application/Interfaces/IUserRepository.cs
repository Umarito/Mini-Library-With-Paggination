public interface IUserRepository
{
    Task<Response<string>> AddAsync(User User);
    Task<Response<List<User>>> GetUsersAsync();
    Task<Response<User>> GetUserByIdAsync(int userId);
    Task<Response<string>> UpdateAsync(int userId,User user);
    Task<Response<string>> DeleteAsync(int userId);
}