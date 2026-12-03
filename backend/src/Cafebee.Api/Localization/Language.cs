using System.Globalization;

namespace Cafebee.Api.Localization;

/// <summary>
/// The languages Cafebee speaks. The request's language comes from the Accept-Language header
/// (or ?lang=), set up with ASP.NET Core's request localization in Program.cs.
/// </summary>
public static class Language
{
    public const string Default = "en";
    public static readonly string[] Supported = ["en", "es", "pt", "fr"];

    /// <summary>The current request's language, e.g. "es". English when unsupported.</summary>
    public static string Current
    {
        get
        {
            var code = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            return Supported.Contains(code) ? code : Default;
        }
    }
}
