using ReadingList.Application.Services;
using ReadingList.Domain.Models;
using ReadingList.Domain.Enums;
using ReadingList.Infrastructure.Repositories;

namespace ReadingList.Tests.Services
{
    public class BookQueryServiceTests
    {
        private readonly InMemoryBookRepository _repo;
        private readonly BookQueryService _bookQueryService;

        public BookQueryServiceTests()
        {
            _repo = new InMemoryBookRepository();
            _bookQueryService = new BookQueryService(_repo);
        }

        [Fact]
        public void GetAllBooks_ShouldReturnAllBooks()
        {
            var b1 = new Book("B1", "A", 2000, 100, Genre.Fantasy);
            var b2 = new Book("B2", "B", 2000, 200, Genre.Software);

            _repo.Add(b1);
            _repo.Add(b2);

            var all = _bookQueryService.GetAllBooks().ToList();
            Assert.Equal(2, all.Count);
            Assert.Contains(b1, all);
            Assert.Contains(b2, all);
        }

        [Fact]
        public void GetFinishedBooks_ShouldReturnOnlyFinished()
        {
            var b1 = new Book("B1", "A", 2000, 100, Genre.Fantasy) { Finished = true };
            var b2 = new Book("B2", "B", 2000, 100, Genre.Fantasy);

            _repo.Add(b1);
            _repo.Add(b2);

            var finished = _bookQueryService.GetFinishedBooks().ToList();
            Assert.Single(finished);
            Assert.Contains(b1, finished);
        }

        [Fact]
        public void GetTopRatedBooks_ShouldReturnSorted()
        {
            var b1 = new Book("B1", "A", 2000, 100, Genre.Fantasy) { Rating = 3 };
            var b2 = new Book("B2", "B", 2000, 100, Genre.Fantasy) { Rating = 5 };
            var b3 = new Book("B3", "C", 2000, 100, Genre.Fantasy) { Rating = 4 };

            _repo.Add(b1);
            _repo.Add(b2);
            _repo.Add(b3);

            var top2 = _bookQueryService.GetTopRatedBooks(2).ToList();
            Assert.Equal(new[] { b2, b3 }, top2);
        }

        [Fact]
        public void GetBooksByAuthor_ShouldReturnMatching()
        {
            var b1 = new Book("Book1", "Alice", 2000, 100, Genre.Fantasy);
            var b2 = new Book("Book2", "Bob", 2000, 100, Genre.Fantasy);

            _repo.Add(b1);
            _repo.Add(b2);

            var result = _bookQueryService.GetBooksByAuthor("ali").ToList();
            Assert.Single(result);
            Assert.Contains(b1, result);
        }
    }
}
