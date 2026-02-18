namespace Chisel.Constants;

public static class Resolutions
{
    public const string R240 = "240p";
    public const string R360 = "360p";
    public const string R480 = "480p";
    public const string R720 = "720p";
    public const string R1080 = "1080p";
    public const string R4k =  "4K";
    
    public static HashSet<string> Available = new(StringComparer.OrdinalIgnoreCase) { R240, R360, R480, R720, R1080, R4k };
}