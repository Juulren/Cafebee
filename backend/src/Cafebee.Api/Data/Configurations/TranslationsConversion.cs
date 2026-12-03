using System.Text.Encodings.Web;
using System.Text.Json;
using Cafebee.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cafebee.Api.Data.Configurations;

/// <summary>
/// Stores translations as one JSON text column, e.g. {"es":{"name":"…","description":"…"}}.
/// Works the same on SQLite and PostgreSQL.
/// </summary>
public static class TranslationsConversion
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // keep "é" readable in the database
    };

    public static string Serialize(Dictionary<string, LocalizedText> value) => JsonSerializer.Serialize(value, Json);

    public static Dictionary<string, LocalizedText> Deserialize(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? new Dictionary<string, LocalizedText>()
            : JsonSerializer.Deserialize<Dictionary<string, LocalizedText>>(value, Json) ?? new();

    public static PropertyBuilder<Dictionary<string, LocalizedText>> StoredAsJson(
        this PropertyBuilder<Dictionary<string, LocalizedText>> property) =>
        property
            .HasConversion(
                v => Serialize(v),
                v => Deserialize(v),
                new ValueComparer<Dictionary<string, LocalizedText>>(
                    (a, b) => Serialize(a!) == Serialize(b!),
                    v => Serialize(v).GetHashCode(),
                    v => Deserialize(Serialize(v))))
            .IsRequired()
            .HasDefaultValue(new Dictionary<string, LocalizedText>());
}
