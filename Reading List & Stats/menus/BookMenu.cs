using ReadingList.Application.Interfaces;
using ReadingList.Application.Interfaces.ServiceInterfaces;
using ReadingList.Application.Services;
using ReadingList.Infrastructure.Export;

namespace ReadingList.App.Menus
{
    public class BookMenu
    {
        private readonly BookService _bookService;
        private readonly BookQueryService _bookQueryService;
        private readonly BookStatisticsService _bookStatisticsService;
        private readonly IBookImportService _bookImportService;
        private readonly JsonExporter _jsonExporter;
        private readonly CsvExporter _csvExporter;

        public BookMenu(
            BookService bookService,
            BookQueryService bookQueryService,
            BookStatisticsService bookStatisticsService,
            IBookImportService bookImportService,
            JsonExporter jsonExporter,
            CsvExporter csvExporter)
        {
            _bookService = bookService;
            _bookQueryService = bookQueryService;
            _bookStatisticsService = bookStatisticsService;
            _bookImportService = bookImportService;
            _jsonExporter = jsonExporter;
            _csvExporter = csvExporter;
        }

        public async Task ShowAsync()
        {
            bool exit = false;

            var commands = new Dictionary<string, Func<Task>>
            {
                { "1", ImportCsvAsync },
                { "2", () => ListBooksAsync(_bookQueryService.GetAllBooks()) },
                { "3", () => ListBooksAsync(_bookQueryService.GetFinishedBooks()) },
                { "4", TopRatedAsync },
                { "5", ByAuthorAsync },
                { "6", MarkFinishedAsync },
                { "7", RateBookAsync },
                { "8", ShowStatsAsync },
                { "9", ExportJsonAsync },
                { "10", ExportCsvAsync },
                { "11", ShowHelpAsync },
                { "12", () => { exit = true; return Task.CompletedTask; } }
            };

            while (!exit)
            {
                Console.WriteLine("\n=== BOOK MENU ===");
                Console.WriteLine("1. Import CSV");
                Console.WriteLine("2. List all books");
                Console.WriteLine("3. Filter finished");
                Console.WriteLine("4. Top rated n");
                Console.WriteLine("5. By author");
                Console.WriteLine("6. Mark finished");
                Console.WriteLine("7. Rate book");
                Console.WriteLine("8. Stats");
                Console.WriteLine("9. Export JSON");
                Console.WriteLine("10. Export CSV");
                Console.WriteLine("11. Help");
                Console.WriteLine("12. Back to main menu");
                Console.Write("Select option: ");

                var input = Console.ReadLine();
                if (commands.ContainsKey(input))
                    await commands[input]();
                else
                    Console.WriteLine("Invalid option.");
            }
        }

        private async Task ImportCsvAsync()
        {
            var files = new[]
            {
                "data/books1.csv",
                "data/books2.csv",
                "data/books3.csv",
                "data/books4.csv",
                "data/books5.csv"
            };
            var results = await _bookImportService.ImportBooksAsync(files);
            Console.WriteLine($"{results.Count(r => r.IsSuccess)} books imported successfully.");
            Console.WriteLine($"{results.Count(r => !r.IsSuccess)} failed/malformed lines.");
        }

        private Task ListBooksAsync(IEnumerable<Domain.Models.Book> books)
        {
            if (!books.Any())
            {
                Console.WriteLine("No books found.");
                return Task.CompletedTask;
            }

            foreach (var b in books)
            {
                Console.WriteLine($"{b.Id} | {b.Title} | {b.Author} | {b.Year} | Finished: {b.Finished} | Rating: {b.Rating}");
            }
            return Task.CompletedTask;
        }

        private async Task TopRatedAsync()
        {
            int n = ReadInt("Enter n: ");
            var topRated = _bookQueryService.GetTopRatedBooks(n);
            await ListBooksAsync(topRated);
        }

        private async Task ByAuthorAsync()
        {
            string author = ReadString("Enter author name (partial match): ");
            var books = _bookQueryService.GetBooksByAuthor(author);
            await ListBooksAsync(books);
        }

        private async Task MarkFinishedAsync()
        {
            Guid id = ReadGuid("Enter book ID to mark finished: ");

            try
            {
                _bookService.MarkFinished(id);
                Console.WriteLine("Book marked finished.");
            }
            catch (KeyNotFoundException)
            {
                Console.WriteLine("Book not found.");
            }

            await Task.CompletedTask;
        }

        private async Task RateBookAsync()
        {
            Guid id = ReadGuid("Enter book ID to rate: ");
            double rating = ReadDouble("Enter rating (0-5): ");

            try
            {
                _bookService.SetRating(id, rating);
                Console.WriteLine("Book rated successfully.");
            }
            catch (KeyNotFoundException)
            {
                Console.WriteLine("Book not found.");
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Invalid rating. Must be between 0 and 5.");
            }

            await Task.CompletedTask;
        }

        private Task ShowStatsAsync()
        {
            Console.WriteLine($"Total books: {_bookStatisticsService.GetTotalBooks()}");
            Console.WriteLine($"Finished books: {_bookStatisticsService.GetFinishedBooksCount()}");
            Console.WriteLine($"Average rating: {_bookStatisticsService.GetAverageRating():F2}");

            Console.WriteLine("Pages by genre:");
            foreach (var kv in _bookStatisticsService.GetPagesByGenre())
                Console.WriteLine($"  {kv.Key}: {kv.Value}");

            Console.WriteLine("Top 3 authors by book count:");
            foreach (var kv in _bookStatisticsService.GetTopAuthors(3))
                Console.WriteLine($"  {kv.Author}: {kv.Count}");

            return Task.CompletedTask;
        }

        private Task ExportJsonAsync()
        {
            string path = ReadString("Enter JSON file path to export: ");
            return _jsonExporter.ExportAsync(_bookQueryService.GetAllBooks(), path);
        }

        private Task ExportCsvAsync()
        {
            string path = ReadString("Enter CSV file path to export: ");
            return _csvExporter.ExportAsync(_bookQueryService.GetAllBooks(), path);
        }

        private Task ShowHelpAsync()
        {
            Console.WriteLine("Commands:");
            Console.WriteLine("1-12 as described in menu.");
            return Task.CompletedTask;
        }

        private string ReadString(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? string.Empty;
        }

        private int ReadInt(string prompt)
        {
            Console.Write(prompt);
            while (!int.TryParse(Console.ReadLine(), out int result))
                Console.Write("Invalid number. Try again: ");
            return int.Parse(Console.ReadLine()!);
        }

        private Guid ReadGuid(string prompt)
        {
            Console.Write(prompt);
            while (!Guid.TryParse(Console.ReadLine(), out Guid id))
                Console.Write("Invalid ID. Try again: ");
            return Guid.Parse(Console.ReadLine()!);
        }

        private double ReadDouble(string prompt)
        {
            Console.Write(prompt);
            while (!double.TryParse(Console.ReadLine(), out double d))
                Console.Write("Invalid number. Try again: ");
            return double.Parse(Console.ReadLine()!);
        }
    }
}
