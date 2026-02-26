using BookHive.Data;
using BookHive.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookHive.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoanController : ControllerBase
{
    private readonly BookHiveContext _context;
    public LoanController(BookHiveContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Borrow([FromBody] LoanRequest request)
    {
        var book = await _context.Books.FindAsync(request.BookId);
        if(book is null) return BadRequest("Book Not Found");

        if(!book.IsAvailable) return BadRequest("Book is not available to borrow");

        var member = await _context.Members.Include(x => x.Loans).FirstOrDefaultAsync(m => m.Id == request.MemberId);
        if(member is null) return BadRequest("Member not found");

        var alreadyBorrowed = await _context.Loans.AnyAsync(
            l => l.MemberId == member.Id &&
            l.BookId == book.Id &&
            l.ReturnDate == null
        );
        if (alreadyBorrowed) return BadRequest($"{member.Name} has already borrowed {book.Title}. Return the book to borrow again");  
        
        var loanCount = member.Loans.Count(l => l.ReturnDate == null);
        if (loanCount >= 3) return BadRequest($"{member.Name} has already borrowed 3 books. Return a book to borrow more");

        var loan = new Loan
        {
            BookId = book.Id,
            MemberId = member.Id,
            LoanDate = DateOnly.FromDateTime(DateTime.Now),
            DueDate = request.dueDate
        };
        book.IsAvailable = false;

        await _context.Loans.AddAsync(loan);
        await _context.SaveChangesAsync();

        return Ok($"Book {book.Title} has been borrowed by {member.Name} until {loan.DueDate}");


    }

    [HttpPatch("return")]
    public async Task<IActionResult> Return([FromBody] ReturnRequest request)
    {
        var book = await _context.Books.FindAsync(request.BookId);
        if(book is null) return BadRequest("Book Not Found");
        var loan = await _context.Loans.FirstOrDefaultAsync(l => l.MemberId == request.MemberId && l.BookId == request.BookId && l.ReturnDate == null);
        if (loan is null) return BadRequest("Loan record not found for this member and book");
        loan.ReturnDate = DateOnly.FromDateTime(DateTime.Now);
        book.IsAvailable = true;
        await _context.SaveChangesAsync();
        return Ok("Book returned successfully");
    }


    [HttpGet]
    public async Task<IActionResult> GetLoans()
    {
        var loans = await _context.Loans
            .Select(l => new
            {
                l.Id,
                l.LoanDate,
                l.DueDate,
                l.ReturnDate,
                BookTitle = l.Book.Title,
                MemberName = l.Member.Name
            })
            .ToListAsync();
        return Ok(loans);
    }
}