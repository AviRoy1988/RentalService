using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RentalApp.API.Data;
using RentalApp.API.Models;

namespace RentalApp.API.Repositories;

public class Repository<T>: IRepository<T> where T : class
{
    private readonly RentalDBContext _context;
    private readonly DbSet<T> dbset;

    public Repository(RentalDBContext context)
    {
        _context = context;
        dbset = _context.Set<T>();
    }

    public async Task<T> AddAsync(T entity)
    {
        dbset.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        dbset.Update(entity);
        await SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        dbset.Remove(entity);
        await SaveChangesAsync();
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await dbset.ToListAsync();
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
