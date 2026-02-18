using System.Diagnostics.CodeAnalysis;

namespace Chisel.Models;

public struct Resolution
{
    public int Width;
    public int Height;

    public static bool TryParse(string s, [NotNullWhen(true)] out Resolution? res)
    {
        switch (s)
        {
            case "240p":
                res = new Resolution
                {
                    Width = 320,
                    Height = 240
                };
                return true;
            case "360p":
                res = new Resolution
                {
                    Width = 640,
                    Height = 360
                };
                return true;
            case "480p":
                res = new Resolution
                {
                    Width = 854,
                    Height = 480
                };
                return true;
            case "720p":
                res = new Resolution
                {
                    Width = 1280,
                    Height = 720
                };
                return true;
            case "1080p":
                res = new Resolution
                {
                    Width = 1920,
                    Height = 1080,
                };
                return true;
            case "4k":
                res = new Resolution
                {
                    Width = 3840,
                    Height = 2160
                };
                return true;
            default:
                res = null;
                return false;
        }
    }
}