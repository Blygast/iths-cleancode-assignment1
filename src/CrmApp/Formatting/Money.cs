using System.Globalization;

namespace CrmApp;

public static class Money
{
    private static readonly CultureInfo Swedish = CultureInfo.GetCultureInfo("sv-SE");

    public static string Format(double value) => value.ToString("0.00", Swedish) + " kr";
}
