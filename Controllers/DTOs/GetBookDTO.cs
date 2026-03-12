namespace BooksSocialNetworkApi.Controllers.DTOs;

public class GetBookDTO
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Summary { get; set; }
}