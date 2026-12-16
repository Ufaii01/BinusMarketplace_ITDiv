using System.Globalization;

namespace BinusMarketplace.WebClient.Services;

public static class Formatter
{
    public static string Rupiah(decimal value)
    {
        var number = Math.Round(value, 0)
            .ToString("N0", CultureInfo.InvariantCulture)
            .Replace(",", ".");

        return $"IDR {number}";
    }

    public static DateTime AsUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }

    public static string RelativeTime(DateTime value)
    {
        var diff = DateTime.UtcNow - AsUtc(value);

        if (diff.TotalMinutes < 1)
        {
            return "just now";
        }

        if (diff.TotalMinutes < 60)
        {
            var minutes = (int)diff.TotalMinutes;
            return minutes == 1 ? "1 min ago" : $"{minutes} mins ago";
        }

        if (diff.TotalHours < 24)
        {
            return $"{(int)diff.TotalHours} hour ago";
        }

        return $"{(int)diff.TotalDays} day ago";
    }
}
