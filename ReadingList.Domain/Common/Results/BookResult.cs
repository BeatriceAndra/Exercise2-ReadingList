using ReadingList.Domain.Models;

namespace ReadingList.Domain.Common.Results
{
    public class BookResult
    {
        public bool IsSuccess { get; private set; }
        public Book? Value { get; private set; }
        public string? ErrorMessage { get; private set; }

        private BookResult(bool isSuccess, Book? value, string? errorMessage)
        {
            IsSuccess = isSuccess;
            Value = value;
            ErrorMessage = errorMessage;
        }

        public static BookResult Ok(Book book)
        {
            return new BookResult(true, book, null);
        }

        public static BookResult Fail(string errorMessage)
        {
            return new BookResult(false, null, errorMessage);
        }
    }
}
