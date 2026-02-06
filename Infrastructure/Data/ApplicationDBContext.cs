using Npgsql;
using Microsoft.EntityFrameworkCore;
public class ApplicationDBContext(DbContextOptions<ApplicationDBContext> options): DbContext(options)
{
    public DbSet<Author> Authors {get; set;}
    public DbSet<Book> Books {get; set;}
    public DbSet<User> Users {get; set;}
    public DbSet<BookLoan> BookLoans {get; set;}
}