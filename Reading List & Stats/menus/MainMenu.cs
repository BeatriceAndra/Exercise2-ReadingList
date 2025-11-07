using ReadingList.App.Menus;
using ReadingList.Application.Interfaces;
using ReadingList.Application.Interfaces.ServiceInterfaces;
using ReadingList.Application.Services;
using ReadingList.Infrastructure.Export;
using ReadingList.Infrastructure.Repositories;

namespace ReadingList.Cli.Menus
{
    public static class MainMenu
    {
        public static async Task Start()
        {
            IBookRepository repo = new InMemoryBookRepository();

            var bookService = new BookService(repo);
            var bookQueryService = new BookQueryService(repo);
            var bookStatisticsService = new BookStatisticsService(repo);

            IBookImportService bookImportService = new BookImportService(repo);

            var jsonExporter = new JsonExporter();
            var csvExporter = new CsvExporter();

            var bookMenu = new BookMenu(
                bookService,
                bookQueryService,
                bookStatisticsService,
                bookImportService,
                jsonExporter,
                csvExporter
            );

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== MAIN MENU ===");
                Console.WriteLine("1. Books");
                Console.WriteLine("2. Exit");
                Console.Write("Select option: ");

                var input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        await bookMenu.ShowAsync();
                        break;
                    case "2":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}
