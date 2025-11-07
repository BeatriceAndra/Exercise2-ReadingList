using ReadingList.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadingList.Application.Interfaces.ServiceInterfaces
{
    public interface IBookStatisticsService
    {
        int GetTotalBooks();
        int GetFinishedBooksCount();
        double GetAverageRating();
        Dictionary<Genre, int> GetPagesByGenre();
        IEnumerable<(string Author, int Count)> GetTopAuthors(int topN);
    }
}
