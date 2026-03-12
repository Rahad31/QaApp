using Microsoft.EntityFrameworkCore;
using QaApp.Core.Interfaces;
using QaApp.Infrastructure.Data;

namespace QaApp.Infrastructure.Repository;

public class Repository<T> : IRepository<T>
    where T : class
{
    private readonly AppDbContext _context;

    private readonly DbSet<T> _table;

    public Repository(
        AppDbContext context
    )
    {
        _context = context;
        _table = context.Set<T>();
    }


    public List<T> GetAll()
    {
        return _table.ToList();
    }


    public T? Get(int id)
    {
        return _table.Find(id);
    }


    public void Add(T entity)
    {
        _table.Add(entity);
    }


    public void Update(T entity)
    {
        _table.Update(entity);
    }


    public void Delete(int id)
    {
        var entity = Get(id);

        if (entity != null)
        {
            _table.Remove(entity);
        }
    }


    public void Save()
    {
        _context.SaveChanges();
    }
}