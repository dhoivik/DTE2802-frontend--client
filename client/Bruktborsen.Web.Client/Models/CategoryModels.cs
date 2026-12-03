using System.ComponentModel.DataAnnotations;

namespace Bruktborsen.Web.Client.Models;

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class CategoryRequest
{
    [Required(ErrorMessage = "Skriv inn et navn")]
    [MaxLength(50, ErrorMessage = "Navnet kan maks være 50 tegn")]
    public string Name { get; set; } = "";
}
