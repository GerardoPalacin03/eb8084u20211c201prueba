using Humanizer;

namespace eb8084u20211c201prueba.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>Text transformations for database names.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public static class StringExtensions
{
    public static string ToSnakeCase(this string text)
    {
        return string.Concat(text.Select((character, index) =>
            index > 0 && char.IsUpper(character) && char.IsLower(text[index - 1])
                ? "_" + char.ToLowerInvariant(character)
                : char.ToLowerInvariant(character).ToString()));
    }

    public static string ToPlural(this string text) => text.Pluralize(false);
}
