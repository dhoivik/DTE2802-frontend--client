namespace Bruktborsen.Web.Client.Services;

// En feil fra API-et, gjort om til noe som kan vises til brukeren.
// Status er HTTP-statuskoden, eller 0 hvis API-et ikke svarte i det hele tatt.
public sealed record ApiError(int Status, string Message)
{
    // Valideringsfeil per felt (feltnavn i PascalCase, slik API-et sender dem)
    public IReadOnlyDictionary<string, string[]> FieldErrors { get; init; } =
        new Dictionary<string, string[]>();

    public bool IsNotFound => Status == 404;
    public bool IsUnauthorized => Status == 401;
}

// Svaret på et API-kall: enten en verdi eller en feil.
// Vanlige feil (400, 403, 404, 409) kastes ikke som exceptions,
// fordi komponentene skal vise dem som meldinger.
public sealed class ApiResult<T>
{
    private ApiResult(T? value, ApiError? error)
    {
        Value = value;
        Error = error;
    }

    public T? Value { get; }
    public ApiError? Error { get; }
    public bool IsSuccess => Error is null;

    public static ApiResult<T> Success(T? value) => new(value, null);
    public static ApiResult<T> Failure(ApiError error) => new(default, error);
}

// Brukes som T for kall uten innhold i svaret (204)
public readonly record struct Nothing;
