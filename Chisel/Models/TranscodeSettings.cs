using System.Diagnostics.CodeAnalysis;
using Chisel.Constants;

namespace Chisel.Models;

public struct TranscodeSettings
{
    public required string BitRate { get; set; }
    public required Resolution Resolution { get; set; }

    public static bool TryParse(string s, [NotNullWhen(true)] out TranscodeSettings? settings)
    {
        var parts = s.Split('_');
        if (parts.Length < 2 || !Resolutions.Available.Contains(parts[0]) || !Bitrates.Available.Contains(parts[1]) ||
            !Resolution.TryParse(parts[0], out var res))
        {
            settings = null;
            return false;
        }

        settings = new TranscodeSettings
        {
            Resolution = res.Value,
            BitRate = parts[1],
        };
        return true;
    }
}