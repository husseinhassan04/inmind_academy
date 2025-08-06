using inmind.lab10.TextFormatterService;

namespace inmind.lab10.Implementation;

public class TextFormatter : ITextFormatter
{
    public string ToPascalCase(string text)
    {
        return string.Join("", text.Split(' ', '-', '_')
            .Where(w => !string.IsNullOrWhiteSpace(w))
            .Select(w => char.ToUpper(w[0]) + w.Substring(1).ToLower()));
    }

    public string ToCamelCase(string text)
    {
        var result = string.Join("", text.Split(' ', '-', '_')
            .Where(w => !string.IsNullOrWhiteSpace(w))
            .Select(w => char.ToUpper(w[0]) + w.Substring(1).ToLower()));
        
        result = result.Substring(0, 1).ToUpper() + result.Substring(1);
        return result;
    }

    public string ToKebabCase(string text)
    {
        return string.Join("-", text.Split(' ', '-', '_')
            .Where(w => !string.IsNullOrWhiteSpace(w))
            .Select(w => w.ToLower()));
    }

    public string ToSnakeCase(string text)
    {
        return string.Join("_", text.Split(' ', '-', '_')
            .Where(w => !string.IsNullOrWhiteSpace(w))
            .Select(w => w.ToLower()));
    }
}