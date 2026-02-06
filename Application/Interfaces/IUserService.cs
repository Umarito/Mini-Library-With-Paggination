public interface IUserService
{
    Task<Response<string>> AddAsync(UserInsertDto userDto);
    Task<Response<List<UserGetDto>>> GetUsersAsync();
    Task<Response<UserGetDto>> GetUserByIdAsync(int userId);
    Task<Response<string>> UpdateAsync(int userId,UserUpdateDto user);
    Task<Response<string>> DeleteAsync(int userId);
}