using System.Linq.Expressions;
using RentalApp.API.Models;

namespace RentalApp.API.Repositories;


public interface IRepository<T> where T : class
{
    Task<T> AddAsync(T entity);
    Task<IEnumerable<T>> GetAllAsync();
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);   

    Task<int> SaveChangesAsync();
}
