using ReadingList.Domain.Enums;

namespace ReadingList.Domain.Models
{
    public class Book
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Pages { get; set; }
        public Genre Genre { get; set; }
        public bool Finished { get; set; } = false;
        public double Rating { get; set; } = 0.0;

        public Book(string title, string author, int year, int pages, Genre genre)
        {
            Title = title;
            Author = author;
            Year = year;
            Pages = pages;
            Genre = genre;
        }

        public void SetRating(double value)
        {
            if (value < 0 || value > 5)
                throw new ArgumentOutOfRangeException(nameof(value), "Rating must be between 0 and 5.");

            Rating = value;
        }

        public void MarkFinished()
        {
            Finished = true;
        }
    }
}
