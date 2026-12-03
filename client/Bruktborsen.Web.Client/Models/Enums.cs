namespace Bruktborsen.Web.Client.Models;

// Samme navn som i API-et. De sendes som tekst i JSON.

public enum Condition { New, LikeNew, Good, Used, Defect }

public enum ListingStatus { Active, Sold, Removed }

public enum OfferStatus { Pending, Accepted, Rejected, Withdrawn }

public enum PriceAssessment { Low, Normal, High, Unknown }
