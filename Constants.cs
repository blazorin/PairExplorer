namespace PairServer;

public static class Constants
{
    public static string IP = "185.31.210.132";
    public static string WebPort = "8545";
    public static string SocketPort = "8546";

    public const bool Secure = false;

    public static int ReservesThreads = 300; // :-)
    public static bool ReservesWSMode = true; // false enters into hard mode

    public static string SwapSignatureFilter = "0xd78ad95fa46c994b6551d0da85fc275fe613ce37657fb8d5e3d130840159d822";
}