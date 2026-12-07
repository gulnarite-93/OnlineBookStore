using Microsoft.EntityFrameworkCore.Storage;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Data.Repositories;

public interface IOrderRepository
{
    Task<List<Order>> GetByUserIdAsync(string userId);
    Task<List<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(int id);
    Task AddOrderAsync(Order order);
    Task<IDbContextTransaction> BeginTransactionAsync();
    Task SaveChangesAsync();
}
