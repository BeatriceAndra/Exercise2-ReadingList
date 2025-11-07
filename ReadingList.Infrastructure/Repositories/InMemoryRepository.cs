using ReadingList.Application.Interfaces;
using System.Collections.Concurrent;

namespace ReadingList.Infrastructure.Repositories;

public class InMemoryRepository<T, TKey> : IRepository<T, TKey> where T : class
{
    private readonly ConcurrentDictionary<TKey, T> _storage = new();
    private readonly Func<T, TKey> _keySelector;

    public InMemoryRepository(Func<T, TKey> keySelector)
    {
        _keySelector = keySelector;
    }

    public T Add(T entity)
    {
        var key = _keySelector(entity);
        if (!_storage.TryAdd(key, entity))
            throw new InvalidOperationException($"Entity with key {key} already exists.");
        return entity;
    }

    public T Update(T entity)
    {
        var key = _keySelector(entity);
        if (!_storage.ContainsKey(key))
            throw new KeyNotFoundException($"Entity with key {key} not found.");
        _storage[key] = entity;
        return entity;
    }

    public bool Delete(TKey id) => _storage.TryRemove(id, out _);

    public T? GetById(TKey id) => _storage.TryGetValue(id, out var entity) ? entity : null;

    public IEnumerable<T> GetAll() => _storage.Values;
}
