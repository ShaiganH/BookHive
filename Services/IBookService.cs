
using BookHive.Models;

namespace BookHive.Services;

public interface IBookService
{
    public Task<Book> CreateBook(Book book);
    public Task<IEnumerable<BookResponse>> GetAllBooks(BookQueryParameters query);
    public Task<BookResponse> GetById(int id);
    public Task<bool> UpdateBook(int id,Book updatedBook);
    public Task<bool> DeleteBook(int id);
    
}