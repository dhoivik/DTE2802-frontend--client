namespace Bruktborsen.Web.Client.Models;

public class UserInfoDto
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public string FullName { get; set; } = "";
    public List<string> Roles { get; set; } = [];
}

public record UpdateProfileRequest(string FullName);
