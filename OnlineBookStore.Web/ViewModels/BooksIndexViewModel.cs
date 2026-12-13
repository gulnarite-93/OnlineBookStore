namespace OnlineBookStore.Web.ViewModels;

public class BooksIndexViewModel
{
    public PagedResultViewModel<BookViewModel> Books { get; set; } = new();
    public List<CategoryViewModel> Categories { get; set; } = [];
    public BookFilterViewModel Filter { get; set; } = new();
    public string? ErrorMessage { get; set; }
}
