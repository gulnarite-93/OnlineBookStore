using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Data.Repositories;

public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(string userId);
    Task AddAsync(Cart cart);
    void RemoveItem(CartItem item);
    void RemoveItems(IEnumerable<CartItem> items);
    Task SaveChangesAsync();
}
