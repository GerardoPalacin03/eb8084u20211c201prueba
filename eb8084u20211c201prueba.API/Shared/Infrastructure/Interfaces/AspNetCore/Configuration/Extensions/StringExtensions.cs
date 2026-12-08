using System.Text.RegularExpressions;

namespace eb8084u20211c201prueba.API.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;

/// <summary>Text transformations for URLs.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public static partial class StringExtensions
{
    public static string ToKebabCase(this string text) => KebabCaseRegex().Replace(text, "-$1").ToLowerInvariant();

    [GeneratedRegex("(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z])")]
    private static partial Regex KebabCaseRegex();
}
