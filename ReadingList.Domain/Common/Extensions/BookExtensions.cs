using ReadingList.Domain.Models;
using ReadingList.Domain.Enums;

namespace ReadingList.Domain.Common.Extensions
{
    public static class BookExtensions
    {
        public static double AverageRating(this IEnumerable<Book> books)
        {
            var list = books.ToList();
            if (!list.Any())
                return 0.0;

            return list.Average(b => b.Rating);
        }

        public static int TotalPages(this IEnumerable<Book> books, Genre genre)
        {
            return books.Where(b => b.Genre == genre).Sum(b => b.Pages);
        }

        public static Dictionary<Genre, int> PagesByGenre(this IEnumerable<Book> books)
        {
            return books.GroupBy(b => b.Genre)
                        .ToDictionary(g => g.Key, g => g.Sum(b => b.Pages));
        }

        public static string ToTitleCaseSafe(this string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(input.ToLower());
        }

        public static IEnumerable<Book> FinishedBooks(this IEnumerable<Book> books)
        {
            return books.Where(b => b.Finished);
        }

        public static IEnumerable<Book> TopRated(this IEnumerable<Book> books, int n)
        {
            return books.OrderByDescending(b => b.Rating).Take(n);
        }
    }
}
