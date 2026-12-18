namespace CrmApp;

public static class Helpers
{
    public static bool IsValidEmail(string email)
    {
        return email.Contains("@");
    }

    public static string Money(double v)
    {
        return v + " kr";
    }

    public static string Fmt(Customer x)
    {
        string r = x.Name + " (" + x.Company + ")";
        if (x.Type == "VIP") r = "** " + r;
        if (x.Type == "Premium") r = "* " + r;
        return r;
    }

    public static double OldCalc(double a, int t)
    {
        // gammal prisberäkning, används inte längre
        if (t == 1) return a * 1.25;
        if (t == 2) return a * 1.125;
        return a * 1.05;
    }
}
