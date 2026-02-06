using System.Net;
using Dapper;
using Microsoft.EntityFrameworkCore;

public class UserRepository(ApplicationDBContext dBContext) : IUserRepository
{
    private readonly ApplicationDBContext _context = dBContext;
    public async Task<Response<string>> AddAsync(User user)
    {
        try
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "User was added successfully");
        }
        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int userId)
    {
        try
        {
            var user = await _context.Authors.FindAsync(userId);
            _context.Authors.RemoveRange(user);
            await _context.SaveChangesAsync();            
            return new Response<string>(HttpStatusCode.OK, "User was deleted successfully");
        }
        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<User>> GetUserByIdAsync(int userId)
    {
        var res = await _context.Users.FindAsync(userId);
        return new Response<User>(HttpStatusCode.OK, "The data: ", res);
    }

    public async Task<Response<List<User>>> GetUsersAsync()
    {
        var res = await _context.Users.ToListAsync();
        return new Response<List<User>>(HttpStatusCode.OK, "The data: ", res);
    }

    public async Task<Response<string>> UpdateAsync(int userId,User user)
    {
        try
        {
            var us = await _context.Users.FindAsync(userId);
            _context.Update(user);
            return new Response<string>(HttpStatusCode.OK, "User was updated successfully");
        }
        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }    
    }
}
