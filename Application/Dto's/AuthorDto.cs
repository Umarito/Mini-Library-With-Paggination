public class AuthorInsertDto
{
    public string FullName{get;set;}=null!;
    public DateTime? BirthDate{get;set;}
    public string? Country{get;set;}
}
public class AuthorUpdateDto
{
    public int Id{get;set;}
    public string FullName{get;set;}=null!;
    public DateTime? BirthDate{get;set;}
    public string? Country{get;set;}
}
public class AuthorGetDto
{
    public int Id{get;set;}
    public string FullName{get;set;}=null!;
    public DateTime? BirthDate{get;set;}
    public string? Country{get;set;}
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;
}