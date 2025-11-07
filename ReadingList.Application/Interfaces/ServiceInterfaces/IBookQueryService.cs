using ReadingList.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadingList.Application.Interfaces.ServiceInterfaces
{
    public interface IBookQueryService
    {
        Book? GetBookById(Guid id);
        IEnumerable<Book> GetAllBooks();
        IEnumerable<Book> GetFinishedBooks();
        IEnumerable<Book> GetBooksByAuthor(string author);
        IEnumerable<Book> GetTopRatedBooks(int n);
    }
}
