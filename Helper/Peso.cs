// Formats peso amounts the same way on every screen (invariant culture, so identical on every PC).
//   Peso.Format(1234.5m) -> "₱ 1,234.50"      Peso.Whole(1234.5m) -> "₱ 1,234"

using System.Globalization;

namespace PMS_v1   // namespace kept as PMS_v1 so every page can see it
{
    public static class Peso
    {
        public const string Symbol = "₱";

        // Amount with two decimals
        public static string Format(decimal value) =>
            Symbol + " " + value.ToString("N2", CultureInfo.InvariantCulture);

        // Same, from a value straight from a database reader
        public static string Format(object value) => Format(Convert.ToDecimal(value));

        // Whole pesos only (for the stat cards)
        public static string Whole(decimal value) =>
            Symbol + " " + value.ToString("N0", CultureInfo.InvariantCulture);

        // Same, from a value straight from a database reader
        public static string Whole(object value) => Whole(Convert.ToDecimal(value));
    }
}