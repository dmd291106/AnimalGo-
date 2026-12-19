public static class BoosterSelection
{
    public static bool ShieldSelected { get; private set; }
    public static bool MagnetSelected { get; private set; }

    public static void SetSelection(
        bool shield, bool magnet)
    {
        ShieldSelected = shield;
        MagnetSelected = magnet;
    }

    public static void Reset()
    {
        ShieldSelected = false;
        MagnetSelected = false;
    }
}