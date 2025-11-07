using ReadingList.Application.Services;
using ReadingList.Domain.Models;
using ReadingList.Domain.Enums;
using ReadingList.Infrastructure.Repositories;

namespace ReadingList.Tests.Services
{
    public class BookStatisticsServiceTests
    {
        private readonly InMemoryBookRepository _repo;
        private readonly BookStatisticsService _bookStatisticsService;

        public BookStatisticsServiceTests()
        {
            _repo = new InMemoryBookRepository();
            _bookStatisticsService = new BookStatisticsService(_repo);
        }

        [Fact]
        public void GetTotalBooks_ShouldReturnCorrectCount()
        {
            _repo.Add(new Book("B1", "A", 2000, 100, Genre.Fantasy));
            _repo.Add(new Book("B2", "B", 2000, 200, Genre.Fantasy));

            Assert.Equal(2, _bookStatisticsService.GetTotalBooks());
        }

        [Fact]
        public void GetFinishedBooksCount_ShouldReturnCorrectCount()
        {
            _repo.Add(new Book("B1", "A", 2000, 100, Genre.Fantasy) { Finished = true });
            _repo.Add(new Book("B2", "B", 2000, 100, Genre.Fantasy));

            Assert.Equal(1, _bookStatisticsService.GetFinishedBooksCount());
        }

        [Fact]
        public void GetAverageRating_ShouldReturnCorrectValue()
        {
            _repo.Add(new Book("B1", "A", 2000, 100, Genre.Fantasy) { Rating = 4 });
            _repo.Add(new Book("B2", "B", 2000, 100, Genre.Fantasy) { Rating = 2 });

            Assert.Equal(3.0, _bookStatisticsService.GetAverageRating());
        }

        [Fact]
        public void GetPagesByGenre_ShouldReturnCorrectSum()
        {
            _repo.Add(new Book("B1", "A", 2000, 100, Genre.Fantasy));
            _repo.Add(new Book("B2", "B", 2000, 50, Genre.Fantasy));
            _repo.Add(new Book("B3", "C", 2000, 30, Genre.Software));

            var pagesByGenre = _bookStatisticsService.GetPagesByGenre();
            Assert.Equal(2, pagesByGenre.Count);
            Assert.Equal(150, pagesByGenre[Genre.Fantasy]);
            Assert.Equal(30, pagesByGenre[Genre.Software]);
        }

        [Fact]
        public void GetTopAuthors_ShouldReturnCorrectOrder()
        {
            _repo.Add(new Book("B1", "A", 2000, 100, Genre.Fantasy));
            _repo.Add(new Book("B2", "A", 2000, 100, Genre.Fantasy));
            _repo.Add(new Book("B3", "B", 2000, 100, Genre.Software));

            var topAuthors = _bookStatisticsService.GetTopAuthors(2).ToList();
            Assert.Equal(2, topAuthors.Count);
            Assert.Equal("A", topAuthors[0].Author);
            Assert.Equal(2, topAuthors[0].Count);
            Assert.Equal("B", topAuthors[1].Author);
        }
    }
}
