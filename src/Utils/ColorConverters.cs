namespace DynamicThemeColor.Utils;

public static class ColorConverters
{
    public static uint? ConvertHexToArgb(string hex) {
        if (string.IsNullOrEmpty(hex) || !hex.StartsWith("#")) return null;

        string cleanHex = hex.Substring(1);

        if (!uint.TryParse(cleanHex, System.Globalization.NumberStyles.HexNumber, null, out uint argb)) return null;
        return cleanHex.Length switch {
            6 => 0xFF000000 | argb,
            8 => argb,
            _ => null,
        };
    }
}
