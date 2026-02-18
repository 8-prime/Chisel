namespace Chisel.Constants;

public class Bitrates
{
    public const string B1Mbps = "1mbps";
    public const string B4Mbps = "4mbps";
    public const string B8Mbps = "8mbps";
    public const string B20Mbps = "20mbps";

    public static HashSet<string> Available = new(StringComparer.OrdinalIgnoreCase) { B1Mbps, B4Mbps, B8Mbps, B20Mbps };
}