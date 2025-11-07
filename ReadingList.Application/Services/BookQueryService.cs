using ReadingList.Application.Interfaces;
using ReadingList.Domain.Common.Extensions;
using ReadingList.Domain.Models;

namespace ReadingList.Application.Services
{
    public class BookQueryService
    {
        private readonly IBookRepository _bookRepository;

        public BookQueryService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public IEnumerable<Book> GetAllBooks() => _bookRepository.GetAll();

        public IEnumerable<Book> GetFinishedBooks() => _bookRepository.GetAll().Where(b => b.Finished);

        public IEnumerable<Book> GetTopRatedBooks(int n) => _bookRepository.GetAll().TopRated(n);

        public IEnumerable<Book> GetBooksByAuthor(string author) => _bookRepository.GetAll().Where(b => b.Author.Contains(author, StringComparison.OrdinalIgnoreCase));
    }
}
