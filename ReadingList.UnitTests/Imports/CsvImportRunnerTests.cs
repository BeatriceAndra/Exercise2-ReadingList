using ReadingList.Infrastructure.Import;

namespace ReadingList.Tests.Imports
{
    public class CsvImportRunnerTests
    {
        [Fact]
        public async Task ParseFilesAsync_ValidAndMalformedLines_ReportsCorrectly()
        {
            var csvContent =
            @"Id,Title,Author,Year,Pages,Genre,Finished,Rating
            1,Valid Book,Author A,2020,300,Software,yes,5
            2,Malformed Book,Author B";

            var tempFile = Path.GetTempFileName();
            await File.WriteAllTextAsync(tempFile, csvContent);

            var runner = new CsvImportRunner();
            var results = await runner.ParseFilesAsync(new[] { tempFile });

            Assert.Equal(2, results.Count());
            Assert.Contains(results, r => r.IsSuccess && r.Value?.Title == "Valid Book");
            Assert.Contains(results, r => !r.IsSuccess && r.ErrorMessage.Contains("Malformed line"));

            File.Delete(tempFile);
        }
    }
}
