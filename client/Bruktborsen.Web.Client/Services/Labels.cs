using System.Globalization;
using Bruktborsen.Web.Client.Models;

namespace Bruktborsen.Web.Client.Services;

// Norske tekster og formatering. Skrevet uten å bruke maskinens språkinnstilling,
// slik at teksten blir lik på serveren og i nettleseren.
public static class Labels
{
    private static readonly NumberFormatInfo Thousands = new() { NumberGroupSeparator = " " };

    private static readonly string[] Months =
        ["jan.", "feb.", "mars", "apr.", "mai", "juni", "juli", "aug.", "sep.", "okt.", "nov.", "des."];

    public static readonly Condition[] Conditions = Enum.GetValues<Condition>();

    public static string Text(Condition condition) => condition switch
    {
        Condition.New => "Ny",
        Condition.LikeNew => "Som ny",
        Condition.Good => "Pent brukt",
        Condition.Used => "Godt brukt",
        Condition.Defect => "Defekt",
        _ => condition.ToString()
    };

    public static string Text(ListingStatus status) => status switch
    {
        ListingStatus.Active => "Aktiv",
        ListingStatus.Sold => "Solgt",
        ListingStatus.Removed => "Fjernet",
        _ => status.ToString()
    };

    public static string Text(OfferStatus status) => status switch
    {
        OfferStatus.Pending => "Venter på svar",
        OfferStatus.Accepted => "Akseptert",
        OfferStatus.Rejected => "Avslått",
        OfferStatus.Withdrawn => "Trukket",
        _ => status.ToString()
    };

    // 12500 -> "12 500 kr"
    public static string Kr(int amount) => amount.ToString("#,0", Thousands) + " kr";

    public static string Kr(double amount) => Kr((int)Math.Round(amount));

    // 5. aug. 2026
    public static string Date(DateTime utc)
    {
        var local = ToLocal(utc);
        return $"{local.Day}. {Months[local.Month - 1]} {local.Year}";
    }

    // "i dag", "i går", "for 5 dager siden", ellers dato
    public static string Ago(DateTime utc)
    {
        var days = (DateTime.Now.Date - ToLocal(utc).Date).Days;
        return days switch
        {
            <= 0 => "i dag",
            1 => "i går",
            < 30 => $"for {days} dager siden",
            _ => Date(utc)
        };
    }

    // Selger- og kjøpernavn er tomt for brukere som ikke har satt navn
    public static string Name(string? name) => string.IsNullOrWhiteSpace(name) ? "Ukjent bruker" : name;

    // API-et sender datoer uten tidssone, men de er UTC
    private static DateTime ToLocal(DateTime utc) => DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime();
}
