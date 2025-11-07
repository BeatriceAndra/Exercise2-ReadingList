using ReadingList.Domain.Models;

namespace ReadingList.Application.Interfaces;

public interface IBookRepository : IRepository<Book, Guid> { }
