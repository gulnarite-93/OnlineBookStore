using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Cart;
using OnlineBookStore.Business.Mappings;
using OnlineBookStore.Data.Repositories;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Business.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IBookRepository _bookRepository;

    public CartService(ICartRepository cartRepository, IBookRepository bookRepository)
    {
        _cartRepository = cartRepository;
        _bookRepository = bookRepository;
    }

    public async Task<ServiceResult<CartDto>> GetCartAsync(string userId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart is null)
        {
            return ServiceResult<CartDto>.Success(new CartDto
            {
                Items = [],
                TotalAmount = 0m,
                UpdatedAt = DateTime.UtcNow
            });
        }

        return ServiceResult<CartDto>.Success(cart.ToDto());
    }

    public async Task<ServiceResult<CartDto>> AddItemAsync(string userId, AddCartItemDto dto)
    {
        if (dto.Quantity < 1)
        {
            return ServiceResult<CartDto>.BadRequest("Miqdar ən az 1 olmalıdır.");
        }

        var book = await _bookRepository.GetByIdAsync(dto.BookId);
        if (book is null)
        {
            return ServiceResult<CartDto>.NotFound("Kitab tapılmadı.");
        }

        var now = DateTime.UtcNow;
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart is null)
        {
            cart = new Cart
            {
                UserId = userId,
                CreatedAt = now,
                UpdatedAt = now
            };
            await _cartRepository.AddAsync(cart);
        }

        var existingItem = cart.Items.FirstOrDefault(i => i.BookId == dto.BookId);
        var targetQuantity = (existingItem?.Quantity ?? 0) + dto.Quantity;

        if (targetQuantity > book.StockQuantity)
        {
            return ServiceResult<CartDto>.BadRequest($"'{book.Title}' üçün kifayət qədər stok yoxdur.");
        }

        if (existingItem is not null)
        {
            existingItem.Quantity = targetQuantity;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                CartId = cart.Id,
                BookId = dto.BookId,
                Quantity = dto.Quantity
            });
        }

        cart.UpdatedAt = now;
        await _cartRepository.SaveChangesAsync();

        var updatedCart = await _cartRepository.GetByUserIdAsync(userId);
        return ServiceResult<CartDto>.Success(updatedCart!.ToDto());
    }

    public async Task<ServiceResult<CartDto>> UpdateItemQuantityAsync(string userId, int bookId, UpdateCartItemDto dto)
    {
        if (dto.Quantity < 1)
        {
            return ServiceResult<CartDto>.BadRequest("Miqdar ən az 1 olmalıdır.");
        }

        var cart = await _cartRepository.GetByUserIdAsync(userId);
        var item = cart?.Items.FirstOrDefault(i => i.BookId == bookId);
        if (cart is null || item is null)
        {
            return ServiceResult<CartDto>.NotFound("Səbətdə bu kitab tapılmadı.");
        }

        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book is null)
        {
            return ServiceResult<CartDto>.NotFound("Kitab tapılmadı.");
        }

        if (dto.Quantity > book.StockQuantity)
        {
            return ServiceResult<CartDto>.BadRequest($"'{book.Title}' üçün kifayət qədər stok yoxdur.");
        }

        item.Quantity = dto.Quantity;
        cart.UpdatedAt = DateTime.UtcNow;
        await _cartRepository.SaveChangesAsync();

        var updatedCart = await _cartRepository.GetByUserIdAsync(userId);
        return ServiceResult<CartDto>.Success(updatedCart!.ToDto());
    }

    public async Task<ServiceResult> RemoveItemAsync(string userId, int bookId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        var item = cart?.Items.FirstOrDefault(i => i.BookId == bookId);
        if (cart is null || item is null)
        {
            return ServiceResult.NotFound("Səbətdə bu kitab tapılmadı.");
        }

        _cartRepository.RemoveItem(item);
        cart.UpdatedAt = DateTime.UtcNow;
        await _cartRepository.SaveChangesAsync();

        return ServiceResult.Success();
    }

    public async Task<ServiceResult> ClearCartAsync(string userId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart is not null && cart.Items.Count > 0)
        {
            _cartRepository.RemoveItems(cart.Items);
            cart.UpdatedAt = DateTime.UtcNow;
            await _cartRepository.SaveChangesAsync();
        }

        return ServiceResult.Success();
    }
}
