using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Cafebee.Api.Localization;

namespace Cafebee.Api.Validation;

/// <summary>
/// Base for Cafebee's validation rules: checks trimmed strings and returns the
/// error message in the request's language (see Localization/Messages.cs).
/// Null or empty values pass here; combine with [Required] when the field is mandatory.
/// </summary>
public abstract class TextRuleAttribute(string message) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is not string text || string.IsNullOrWhiteSpace(text)) return ValidationResult.Success;
        return IsValidText(text.Trim())
            ? ValidationResult.Success
            : new ValidationResult(Messages.Get(message, MessageArgs), [context.MemberName!]);
    }

    protected virtual object?[] MessageArgs => [];

    protected abstract bool IsValidText(string text);
}

/// <summary>A person's name: letters (any language), spaces, apostrophes, dots and hyphens.</summary>
public sealed partial class PersonNameAttribute() : TextRuleAttribute(
    "Use letters only (spaces, apostrophes, dots and hyphens are fine).")
{
    [GeneratedRegex(@"^\p{L}[\p{L}\p{M} .'’-]*$")]
    private static partial Regex Pattern();

    protected override bool IsValidText(string text) => text.Length is >= 2 and <= 80 && Pattern().IsMatch(text);
}

/// <summary>A phone number: digits with optional +, spaces, dots, dashes and brackets; 7 to 15 digits.</summary>
public sealed partial class PhoneNumberAttribute() : TextRuleAttribute("Enter a valid phone number (7 to 15 digits).")
{
    [GeneratedRegex(@"^\+?[0-9 ().-]+$")]
    private static partial Regex Pattern();

    protected override bool IsValidText(string text) =>
        text.Length <= 30 && Pattern().IsMatch(text) && text.Count(char.IsAsciiDigit) is >= 7 and <= 15;
}

/// <summary>An email with a real-looking domain (name@example.com), stricter than [EmailAddress].</summary>
public sealed partial class StrictEmailAttribute() : TextRuleAttribute("Enter a valid email address.")
{
    [GeneratedRegex(@"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)*\.[A-Za-z]{2,}$")]
    private static partial Regex Pattern();

    protected override bool IsValidText(string text) => text.Length <= 120 && Pattern().IsMatch(text);
}

/// <summary>An absolute http or https address.</summary>
public sealed class WebUrlAttribute() : TextRuleAttribute("Paste a valid image URL (starting with http or https).")
{
    protected override bool IsValidText(string text) =>
        Uri.TryCreate(text, UriKind.Absolute, out var uri) &&
        (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp) &&
        !string.IsNullOrEmpty(uri.Host);
}

/// <summary>A Material Symbols icon name: lowercase letters, digits and underscores.</summary>
public sealed partial class IconNameAttribute() : TextRuleAttribute("Use lowercase letters, numbers and underscores.")
{
    [GeneratedRegex(@"^[a-z0-9_]{1,50}$")]
    private static partial Regex Pattern();

    protected override bool IsValidText(string text) => Pattern().IsMatch(text);
}

/// <summary>Free text whose length is counted after trimming, so "   " doesn't pass as 3 characters.</summary>
public sealed class TrimmedLengthAttribute(int minimum, int maximum) : TextRuleAttribute(
    minimum > 0 ? "Write between {0} and {1} characters." : "Write at most {1} characters.")
{
    protected override object?[] MessageArgs => [minimum, maximum];

    protected override bool IsValidText(string text) => text.Length >= minimum && text.Length <= maximum;
}
