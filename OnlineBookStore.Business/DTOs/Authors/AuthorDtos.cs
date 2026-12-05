namespace OnlineBookStore.Business.DTOs.Authors;

public class AuthorDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Biography { get; set; }
}

public class CreateAuthorDto
{
    public string FullName { get; set; } = string.Empty;
    public string? Biography { get; set; }
}

public class UpdateAuthorDto
{
    public string FullName { get; set; } = string.Empty;
    public string? Biography { get; set; }
}
