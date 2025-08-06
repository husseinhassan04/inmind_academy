namespace inmind.lab10.TextFormatterService;

public interface ITextFormatter
{
    public string ToPascalCase(string text);
    public string ToCamelCase(string text);
    public string ToKebabCase(string text);
    public string ToSnakeCase(string text);
    
}