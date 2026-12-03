using System.Security.Cryptography;

namespace Cafebee.Api.Models;

/// <summary>
/// Short, random, human-friendly codes (e.g. "K7M2Q9TX") that customers use to track
/// an order or manage a reservation without exposing database ids.
/// </summary>
public static class ReferenceCode
{
    // No 0/O or 1/I so codes are easy to read aloud.
    private const string Alphabet = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";
    public const int Length = 8;

    public static string New() => RandomNumberGenerator.GetString(Alphabet, Length);
}
