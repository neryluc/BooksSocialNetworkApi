namespace BooksSocialNetworkApi.Services.Output;

public class CreateUserResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Profile { get; set; }
    public string Email { get; set; }
}