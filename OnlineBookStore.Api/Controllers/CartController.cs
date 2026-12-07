using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Business.DTOs.Cart;
using OnlineBookStore.Business.Services;

namespace OnlineBookStore.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class CartController : CatalogControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCart()
    {
        return HandleResult(await _cartService.GetCartAsync(GetCurrentUserId()));
    }

    [HttpPost("items")]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddItem([FromBody] AddCartItemDto dto)
    {
        return HandleResult(await _cartService.AddItemAsync(GetCurrentUserId(), dto));
    }

    [HttpPut("items/{bookId:int}")]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateItemQuantity(int bookId, [FromBody] UpdateCartItemDto dto)
    {
        return HandleResult(await _cartService.UpdateItemQuantityAsync(GetCurrentUserId(), bookId, dto));
    }

    [HttpDelete("items/{bookId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveItem(int bookId)
    {
        return HandleResult(await _cartService.RemoveItemAsync(GetCurrentUserId(), bookId));
    }

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ClearCart()
    {
        return HandleResult(await _cartService.ClearCartAsync(GetCurrentUserId()));
    }
}
