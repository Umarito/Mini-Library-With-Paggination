public class BookLoanInsertDto
{
    public int BookId{get;set;}
    public int UserId{get;set;}
    public DateTime LoanDate{get;set;}=DateTime.Now;
    public DateTime ReturnDate{get;set;}
}
public class BookLoanUpdateDto
{
    public int Id{get;set;}
    public int BookId{get;set;}
    public int UserId{get;set;}
    public DateTime LoanDate{get;set;}=DateTime.Now;
    public DateTime ReturnDate{get;set;}
}
public class BookLoanGetDto
{
    public int Id{get;set;}
    public int BookId{get;set;}
    public int UserId{get;set;}
    public DateTime LoanDate{get;set;}=DateTime.Now;
    public DateTime ReturnDate{get;set;}
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;
}