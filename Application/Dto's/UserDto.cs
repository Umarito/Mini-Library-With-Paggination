using System.ComponentModel.DataAnnotations;

public class UserInsertDto
{
    public string? FullName{get;set;}
    public string? Email{get;set;}
    public DateTime RegisteredAt{get;set;}=DateTime.Now;
}
public class UserUpdateDto
{
    public int Id{get;set;}
    public string? FullName{get;set;}
    public string? Email{get;set;}
    public DateTime RegisteredAt{get;set;}=DateTime.Now;
}
public class UserGetDto
{
    public int Id{get;set;}
    public string? FullName{get;set;}
    public string? Email{get;set;}
    public DateTime RegisteredAt{get;set;}=DateTime.Now;
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;
}