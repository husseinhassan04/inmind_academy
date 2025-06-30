using System.Globalization;

namespace Lab1Inmind.Services;

public class DateService: IDateService
{
    public object GetDateByLanguage(string languageHeader)
    {
        languageHeader = languageHeader?.Split(',')[0].Trim();
        if (string.IsNullOrEmpty(languageHeader))
            languageHeader = "en-US";

        var isValidCulture = CultureInfo.GetCultures(CultureTypes.AllCultures)
            .Any(c => c.Name.Equals(languageHeader, StringComparison.OrdinalIgnoreCase));

        if (!isValidCulture)
            throw new CultureNotFoundException();

        var culture = new CultureInfo(languageHeader);
        var formattedDate = DateTime.Now.ToString(culture);

        Console.WriteLine($"Accepted language '{languageHeader}' is valid.");

        return new
        {
            Language = culture.Name,
            Date = formattedDate
        };
    }
}