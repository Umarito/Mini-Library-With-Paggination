using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(UserInsertDto user)
    {
        return await userService.AddAsync(user);
    }
    [HttpPut("{userId}")]
    public async Task<Response<string>> UpdateAsync(int userId,UserUpdateDto user)
    {
        return await userService.UpdateAsync(userId,user);
    }
    [HttpDelete]
    public async Task<Response<string>> DeleteAsync(int userId)
    {
        return await userService.DeleteAsync(userId);
    }
    [HttpGet]
    public async Task<Response<List<UserGetDto>>> GetUsersAsync()
    {
        return await userService.GetUsersAsync();
    }
    
    [HttpGet("{userId}")]
    public async Task<Response<UserGetDto>> GetUserByIdAsync(int userId)
    {
        return await userService.GetUserByIdAsync(userId);
    }
}