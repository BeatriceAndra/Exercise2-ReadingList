using ReadingList.Application.Services;
using ReadingList.Domain.Models;
using ReadingList.Domain.Enums;
using ReadingList.Infrastructure.Repositories;

namespace ReadingList.Tests.Services
{
    public class BookServiceTests
    {
        private readonly InMemoryBookRepository _repo;
        private readonly BookService _bookService;

        public BookServiceTests()
        {
            _repo = new InMemoryBookRepository();
            _bookService = new BookService(_repo);
        }

        [Fact]
        public void AddBook_ShouldAddBook()
        {
            var book = new Book("Test Book", "Author", 2023, 100, Genre.Fantasy);
            _bookService.AddBook(book);

            var allBooks = _repo.GetAll();
            Assert.Contains(book, allBooks);
        }

        [Fact]
        public void UpdateBook_ShouldModifyBook()
        {
            var book = new Book("Old Title", "Author", 2020, 200, Genre.Software);
            _bookService.AddBook(book);

            book.Title = "New Title";
            _bookService.UpdateBook(book);

            var updated = _repo.GetById(book.Id);
            Assert.Equal("New Title", updated.Title);
        }

        [Fact]
        public void DeleteBook_ShouldRemoveBook()
        {
            var book = new Book("To Delete", "Author", 2010, 150, Genre.Other);
            _bookService.AddBook(book);

            bool deleted = _bookService.DeleteBook(book.Id);

            Assert.True(deleted);
            Assert.Empty(_repo.GetAll());
        }

        [Fact]
        public void DeleteBook_NonExistent_ReturnsFalse()
        {
            bool deleted = _bookService.DeleteBook(Guid.NewGuid());
            Assert.False(deleted);
        }

        [Fact]
        public void MarkFinished_ShouldSetFinishedTrue()
        {
            var book = new Book("Finish Me", "Author", 2000, 120, Genre.Fantasy);
            _bookService.AddBook(book);

            _bookService.MarkFinished(book.Id);
            var updated = _repo.GetById(book.Id);
            Assert.True(updated.Finished);
        }

        [Fact]
        public void SetRating_ShouldUpdateRating()
        {
            var book = new Book("Rate Me", "Author", 2000, 120, Genre.Fantasy);
            _bookService.AddBook(book);

            _bookService.SetRating(book.Id, 4.5);
            var updated = _repo.GetById(book.Id);
            Assert.Equal(4.5, updated.Rating);
        }
    }
}
