using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Cart;

namespace OnlineBookStore.Business.Services;

public interface ICartService
{
    Task<ServiceResult<CartDto>> GetCartAsync(string userId);
    Task<ServiceResult<CartDto>> AddItemAsync(string userId, AddCartItemDto dto);
    Task<ServiceResult<CartDto>> UpdateItemQuantityAsync(string userId, int bookId, UpdateCartItemDto dto);
    Task<ServiceResult> RemoveItemAsync(string userId, int bookId);
    Task<ServiceResult> ClearCartAsync(string userId);
}
