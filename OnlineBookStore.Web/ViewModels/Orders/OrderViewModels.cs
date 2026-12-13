using System.ComponentModel.DataAnnotations;
using System.Globalization;
using OnlineBookStore.Web.ViewModels.Cart;

namespace OnlineBookStore.Web.ViewModels.Orders;

public class OrderViewModel
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string ShippingAddress { get; set; } = string.Empty;
    public List<OrderItemViewModel> Items { get; set; } = [];

    public bool IsPending => string.Equals(Status, "Pending", StringComparison.OrdinalIgnoreCase);

    public string FormattedOrderDate => FormatDate(OrderDate);
    public string FormattedTotalAmount => CartViewModel.FormatCurrency(TotalAmount);

    public string StatusDisplayName => Status switch
    {
        "Pending" => "Gözləyir",
        "Paid" => "Ödənilib",
        "Shipped" => "Göndərilib",
        "Delivered" => "Çatdırılıb",
        "Cancelled" => "Ləğv edilib",
        _ => Status
    };

    public string StatusBadgeClass => Status switch
    {
        "Pending" => "bg-warning text-dark",
        "Paid" => "bg-success",
        "Shipped" => "bg-info text-dark",
        "Delivered" => "bg-primary",
        "Cancelled" => "bg-secondary",
        _ => "bg-secondary"
    };

    internal static string FormatDate(DateTime dateTime)
    {
        var utcDate = dateTime.Kind == DateTimeKind.Local
            ? dateTime.ToUniversalTime()
            : DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
        return utcDate.ToLocalTime().ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
    }
}

public class OrderItemViewModel
{
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }

    public string FormattedUnitPrice => CartViewModel.FormatCurrency(UnitPrice);
    public string FormattedSubtotal => CartViewModel.FormatCurrency(Subtotal);
}

public class CheckoutViewModel
{
    public CartViewModel Cart { get; set; } = new();

    [Display(Name = "Çatdırılma ünvanı")]
    [MaxLength(300, ErrorMessage = "Çatdırılma ünvanı 300 simvoldan uzun ola bilməz.")]
    public string ShippingAddress { get; set; } = string.Empty;
}

public class PayViewModel
{
    public int OrderId { get; set; }
    public OrderViewModel? Order { get; set; }

    [Display(Name = "Kart sahibinin adı")]
    public string CardHolderName { get; set; } = string.Empty;

    [Display(Name = "Kart nömrəsi")]
    public string CardNumber { get; set; } = string.Empty;

    [Display(Name = "Bitmə ayı")]
    public int? ExpiryMonth { get; set; }

    [Display(Name = "Bitmə ili")]
    public int? ExpiryYear { get; set; }

    [Display(Name = "CVV")]
    public string Cvv { get; set; } = string.Empty;
}

public class PaymentResultViewModel
{
    public int PaymentId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string TransactionReference { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string CardLast4 { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }

    public bool IsSucceeded => string.Equals(Status, "Succeeded", StringComparison.OrdinalIgnoreCase);
    public string StatusDisplayName => IsSucceeded ? "Uğurlu" : "Uğursuz";
    public string StatusBadgeClass => IsSucceeded ? "bg-success" : "bg-danger";
    public string FormattedAmount => CartViewModel.FormatCurrency(Amount);
    public string FormattedCreatedAt => OrderViewModel.FormatDate(CreatedAt);
}

public class OrderDetailsViewModel
{
    public OrderViewModel Order { get; set; } = new();
    public List<PaymentResultViewModel> Payments { get; set; } = [];
    public string? PaymentsErrorMessage { get; set; }
}
