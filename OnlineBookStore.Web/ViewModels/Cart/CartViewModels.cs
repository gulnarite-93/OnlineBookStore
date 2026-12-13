using System.Globalization;

namespace OnlineBookStore.Web.ViewModels.Cart;

public class CartViewModel
{
    public int Id { get; set; }
    public List<CartItemViewModel> Items { get; set; } = [];
    public decimal TotalAmount { get; set; }
    public DateTime UpdatedAt { get; set; }

    public string FormattedTotalAmount => FormatCurrency(TotalAmount);

    internal static string FormatCurrency(decimal value) =>
        value.ToString("0.00", CultureInfo.InvariantCulture).Replace(".", ",") + " ₼";
}

public class CartItemViewModel
{
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }
    public string? CoverImageUrl { get; set; }

    public string FormattedUnitPrice => CartViewModel.FormatCurrency(UnitPrice);
    public string FormattedSubtotal => CartViewModel.FormatCurrency(Subtotal);
}

public class AddToCartViewModel
{
    public int BookId { get; set; }
    public int Quantity { get; set; } = 1;
    public string? ReturnUrl { get; set; }
}
