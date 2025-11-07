using ReadingList.Application.Interfaces;
using ReadingList.Application.Interfaces.ServiceInterfaces;
using ReadingList.Domain.Models;

namespace ReadingList.Application.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public Book AddBook(Book book)
        {
            _bookRepository.Add(book);
            return book;
        }

        public Book UpdateBook(Book book)
        {
            var existing = _bookRepository.GetById(book.Id);
            if (existing == null)
                throw new KeyNotFoundException($"Book with Id {book.Id} not found.");

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Year = book.Year;
            existing.Pages = book.Pages;
            existing.Genre = book.Genre;
            existing.Rating = book.Rating;
            existing.Finished = book.Finished;

            _bookRepository.Update(existing);
            return existing;
        }

        public bool DeleteBook(Guid id)
        {
            var existing = _bookRepository.GetById(id);
            if (existing == null)
                return false;

            _bookRepository.Delete(id);
            return true;
        }

        public void MarkFinished(Guid id)
        {
            var book = _bookRepository.GetById(id);
            if (book == null)
                throw new KeyNotFoundException($"Book with Id {id} not found.");

            book.MarkFinished();
            _bookRepository.Update(book);
        }

        public void SetRating(Guid id, double rating)
        {
            var book = _bookRepository.GetById(id);
            if (book == null)
                throw new KeyNotFoundException($"Book with Id {id} not found.");

            book.SetRating(rating);
            _bookRepository.Update(book);
        }
    }
}
