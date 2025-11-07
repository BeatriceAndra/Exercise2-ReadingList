namespace ReadingList.Application.Interfaces;

public interface IRepository<T, TKey>
{
    T Add(T entity);
    T Update(T entity);
    bool Delete(TKey id);
    T? GetById(TKey id);
    IEnumerable<T> GetAll();
}
