using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Business.DTOs.Orders;
using OnlineBookStore.Business.DTOs.Payments;
using OnlineBookStore.Business.Services;
using OnlineBookStore.Domain.Constants;

namespace OnlineBookStore.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class OrdersController : CatalogControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IPaymentService _paymentService;

    public OrdersController(IOrderService orderService, IPaymentService paymentService)
    {
        _orderService = orderService;
        _paymentService = paymentService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Checkout([FromBody] CreateOrderDto dto)
    {
        var result = await _orderService.CheckoutAsync(GetCurrentUserId(), dto);
        if (!result.IsSuccess)
        {
            return MapError(result);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMyOrders()
    {
        return HandleResult(await _orderService.GetMyOrdersAsync(GetCurrentUserId()));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        return HandleResult(await _orderService.GetMyOrderByIdAsync(GetCurrentUserId(), id));
    }

    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(int id)
    {
        return HandleResult(await _orderService.CancelOrderAsync(GetCurrentUserId(), id));
    }

    [HttpGet("all")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(List<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll()
    {
        return HandleResult(await _orderService.GetAllOrdersAsync());
    }

    [HttpPut("{id:int}/status")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto)
    {
        return HandleResult(await _orderService.UpdateOrderStatusAsync(id, dto));
    }

    [HttpPost("{id:int}/pay")]
    [ProducesResponseType(typeof(PaymentResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PaymentResultDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Pay(int id, [FromBody] PayOrderDto dto)
    {
        var result = await _paymentService.PayOrderAsync(GetCurrentUserId(), id, dto);
        if (result.IsSuccess)
        {
            return Ok(result.Data);
        }

        if (result.Data is not null)
        {
            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Ödəniş uğursuz oldu",
                Detail = result.ErrorMessage,
                Instance = HttpContext.Request.Path
            };
            problemDetails.Extensions["payment"] = result.Data;
            return BadRequest(problemDetails);
        }

        return MapError(result);
    }

    [HttpGet("{id:int}/payments")]
    [ProducesResponseType(typeof(List<PaymentResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPayments(int id)
    {
        return HandleResult(await _paymentService.GetOrderPaymentsAsync(
            GetCurrentUserId(),
            User.IsInRole(AppRoles.Admin),
            id));
    }
}
