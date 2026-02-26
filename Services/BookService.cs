using BookHive.Controllers;
using BookHive.Data;
using BookHive.Models;
using Microsoft.EntityFrameworkCore;
namespace BookHive.Services;

public class BookService : IBookService
{
    private readonly BookHiveContext _context;

    //Dependency Injection
    public BookService(BookHiveContext context)
    {
        _context = context;
    }
    
        public async Task<Book> CreateBook(Book book)
    {
        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<bool> DeleteBook(int id)
    {    
        var rowsAffected = await _context.Books.Where(b => b.Id == id).ExecuteDeleteAsync();
        return rowsAffected > 0;
    }

    public async Task<IEnumerable<BookResponse>> GetAllBooks(BookQueryParameters query)
    {
        var booksQuery = _context.Books.AsQueryable();

        //Applying searching by Title

        if(!string.IsNullOrEmpty(query.Title))
        {
           booksQuery =  booksQuery.Where(b => b.Title.Contains(query.Title.Trim()));
        }

        //Applying filtering by Author
        if(!string.IsNullOrEmpty(query.Author))
        {
            booksQuery = booksQuery.Where(b => b.Author.Contains(query.Author));
        }
        return await booksQuery.Select(b => new BookResponse
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            ISBN = b.ISBN,
            PublishedDate = b.PublishedDate,
            IsAvailable = b.IsAvailable
        }).ToListAsync();
        
        
        
    }

    public async Task<BookResponse> GetById(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is null) return null;
        return new BookResponse
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            ISBN = book.ISBN,
            PublishedDate = book.PublishedDate,
            IsAvailable = book.IsAvailable
        };
    }

    public async Task<bool> UpdateBook(int id, Book newBook)
    {
        
        var existingBook = await _context.Books.FindAsync(id);
        if (existingBook is null) return false;

        existingBook.Title = newBook.Title;
        existingBook.Author = newBook.Author;
        existingBook.ISBN = newBook.ISBN;
        existingBook.PublishedDate = newBook.PublishedDate;

        await _context.SaveChangesAsync();
        return true;
    }

}