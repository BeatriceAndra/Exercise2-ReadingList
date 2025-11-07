using ReadingList.Application.Interfaces;
using ReadingList.Application.Interfaces.ServiceInterfaces;
using ReadingList.Domain.Common.Extensions;
using ReadingList.Domain.Enums;
using ReadingList.Domain.Models;

namespace ReadingList.Application.Services
{
    public class BookStatisticsService : IBookStatisticsService
    {
        private readonly IBookRepository _bookRepository;

        public BookStatisticsService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public int GetTotalBooks() => _bookRepository.GetAll().Count();

        public int GetFinishedBooksCount() => _bookRepository.GetAll().Count(b => b.Finished);

        public double GetAverageRating() => _bookRepository.GetAll().AverageRating();

        public Dictionary<Genre, int> GetPagesByGenre() => _bookRepository.GetAll().PagesByGenre();

        public IEnumerable<(string Author, int Count)> GetTopAuthors(int topN) => _bookRepository.GetAll().GroupBy(b => b.Author).Select(g => (Author: g.Key, Count: g.Count())).OrderByDescending(x => x.Count).Take(topN);
    }
}
