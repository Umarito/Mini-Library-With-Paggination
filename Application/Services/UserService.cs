using System.Net;
using AutoMapper;
public class UserService(IMapper mapper,IUserRepository UserRepository) : IUserService
{
    private readonly IUserRepository _repo = UserRepository;
    private readonly IMapper _mapper = mapper;
    public async Task<Response<string>> AddAsync(UserInsertDto UserDto)
    {
        var User = _mapper.Map<User>(UserDto);
        return await _repo.AddAsync(User);
    }

    public async Task<Response<string>> DeleteAsync(int UserId)
    {
        return await _repo.DeleteAsync(UserId);
    }

    public async Task<Response<UserGetDto>> GetUserByIdAsync(int UserId)
    {
        var User = await _repo.GetUserByIdAsync(UserId);
        return _mapper.Map<Response<UserGetDto>>(User);
    }

    public async Task<Response<List<UserGetDto>>> GetUsersAsync()
    {
        var Users = await _repo.GetUsersAsync();
        return _mapper.Map<Response<List<UserGetDto>>>(Users);
    }

    public async Task<Response<string>> UpdateAsync(int UserId,UserUpdateDto User)
    {
        var user = _mapper.Map<User>(User); 
        return await _repo.UpdateAsync(UserId,user);
    }
}
