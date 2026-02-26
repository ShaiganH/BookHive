using BookHive.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHive.Data;

public class BookHiveContext : DbContext
{
    public BookHiveContext(DbContextOptions<BookHiveContext>options) : base(options)
    {
        
    }
    public DbSet<Book> Books { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Loan> Loans { get; set; }

    
}