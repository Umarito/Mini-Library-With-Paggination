using System.ComponentModel.DataAnnotations;

public class BookInsertDto
{
    public string? Title{get;set;}
    public int PublishedYear{get;set;}
    public string? Genre{get;set;}
    public int AuthorId{get;set;}
}
public class BookUpdateDto
{
    public int Id{get;set;}
    public string? Title{get;set;}
    public int PublishedYear{get;set;}
    public string? Genre{get;set;}
    public int AuthorId{get;set;}
}
public class BookGetDto
{
    public int Id{get;set;}
    public string? Title{get;set;}
    public int PublishedYear{get;set;}
    public string? Genre{get;set;}
    public int AuthorId{get;set;}
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;
}