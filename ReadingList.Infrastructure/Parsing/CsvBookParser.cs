using ReadingList.Domain.Models;
using ReadingList.Domain.Enums;
using System.Globalization;

namespace ReadingList.Infrastructure.Import;

public class CsvBookParser
{
    public static Book? ParseLine(string line)
    {
        var parts = line.Split(',');
        if (parts.Length < 7)
            return null;

        var book = new Book(
            parts[1].Trim(),
            parts[2].Trim(),
            int.TryParse(parts[3], out var year) ? year : 0,
            int.TryParse(parts[4], out var pages) ? pages : 0,
            Enum.TryParse<Genre>(parts[5].Trim(), true, out var genre) ? genre : Genre.Other
        );

        if (parts[6].Trim().ToLower() == "yes")
            book.MarkFinished();

        if (parts.Length > 7 && double.TryParse(parts[7], NumberStyles.Any, CultureInfo.InvariantCulture, out var rating))
            book.SetRating(rating);

        return book;
    }

    public static IEnumerable<Book> ParseFile(string filePath)
    {
        if (!File.Exists(filePath)) yield break;

        var lines = File.ReadAllLines(filePath);
        foreach (var line in lines.Skip(1)) // skip header
        {
            var book = ParseLine(line);
            if (book != null)
                yield return book;
        }
    }
}