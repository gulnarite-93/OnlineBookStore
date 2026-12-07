using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Data.Repositories;

public interface IPaymentRepository
{
    Task<List<Payment>> GetByOrderIdAsync(int orderId);
    Task AddAsync(Payment payment);
    Task SaveChangesAsync();
}
