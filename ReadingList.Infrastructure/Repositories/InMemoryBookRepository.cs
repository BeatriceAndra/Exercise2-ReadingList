using ReadingList.Application.Interfaces;
using ReadingList.Domain.Models;

namespace ReadingList.Infrastructure.Repositories;

public class InMemoryBookRepository : InMemoryRepository<Book, Guid>, IBookRepository
{
    public InMemoryBookRepository() : base(b => b.Id) { }
}