using System.ComponentModel.DataAnnotations;

namespace Bruktborsen.Web.Client.Models;

public class ListingDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int Price { get; set; }
    public Condition Condition { get; set; }
    public ListingStatus Status { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedDate { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = "";
}

public class ListingDetailsDto : ListingDto
{
    public string? Description { get; set; }
    public DateTime? SoldDate { get; set; }
    public int? SoldPrice { get; set; }
    public string SellerId { get; set; } = "";
    public string SellerName { get; set; } = "";
    public int OfferCount { get; set; }
    public PriceAssessment PriceAssessment { get; set; }
}

// Skjemamodell for ny/endret annonse. Reglene er de samme som API-et bruker,
// slik at brukeren får feilmeldingene før skjemaet sendes.
public class ListingRequest
{
    [Required(ErrorMessage = "Skriv inn en tittel")]
    [MaxLength(100, ErrorMessage = "Tittelen kan maks være 100 tegn")]
    public string Title { get; set; } = "";

    [MaxLength(2000, ErrorMessage = "Beskrivelsen kan maks være 2000 tegn")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Skriv inn en pris")]
    [Range(1, int.MaxValue, ErrorMessage = "Prisen må være minst 1 kr")]
    public int? Price { get; set; }

    [Required(ErrorMessage = "Velg tilstand")]
    public Condition? Condition { get; set; }

    // Et tomt felt i skjemaet betyr «ingen bilde», og sendes som null i stedet for tom tekst
    [MaxLength(500, ErrorMessage = "Bildeadressen kan maks være 500 tegn")]
    [Url(ErrorMessage = "Bildeadressen må være en gyldig nettadresse (https://...)")]
    public string? ImageUrl
    {
        get => imageUrl;
        set => imageUrl = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private string? imageUrl;

    [Required(ErrorMessage = "Velg en kategori")]
    [Range(1, int.MaxValue, ErrorMessage = "Velg en kategori")]
    public int? CategoryId { get; set; }
}

// Søk og filtre på annonselista. Tomme verdier utelates fra URL-en.
public class ListingQuery
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public Condition? Condition { get; set; }
    public int? MinPrice { get; set; }
    public int? MaxPrice { get; set; }
    public string? Sort { get; set; }

    public string ToQueryString()
    {
        var parts = new List<string>();
        Add("search", string.IsNullOrWhiteSpace(Search) ? null : Search.Trim());
        Add("categoryId", CategoryId?.ToString());
        Add("condition", Condition?.ToString());
        Add("minPrice", MinPrice?.ToString());
        Add("maxPrice", MaxPrice?.ToString());
        Add("sort", string.IsNullOrWhiteSpace(Sort) ? null : Sort);
        return parts.Count == 0 ? "" : "?" + string.Join("&", parts);

        void Add(string name, string? value)
        {
            if (value is not null) parts.Add($"{name}={Uri.EscapeDataString(value)}");
        }
    }
}
