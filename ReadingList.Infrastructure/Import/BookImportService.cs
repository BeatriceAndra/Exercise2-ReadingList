using ReadingList.Application.Interfaces;
using ReadingList.Application.Interfaces.ServiceInterfaces;
using ReadingList.Domain.Common.Results;
using ReadingList.Infrastructure.Import;

public class BookImportService : IBookImportService
{
    private readonly CsvImportRunner _runner = new CsvImportRunner();
    private readonly IBookRepository _bookRepository;

    public BookImportService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<IEnumerable<BookResult>> ImportBooksAsync(IEnumerable<string> filePaths)
    {
        var results = await _runner.ParseFilesAsync(filePaths);

        foreach (var r in results.Where(r => r.IsSuccess))
        {
            _bookRepository.Add(r.Value);
        }

        return results;
    }
}
