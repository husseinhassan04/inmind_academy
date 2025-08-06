namespace inmind.lab10.TextFormatterService;

public interface ITextInput
{
    public Task<string> LoadFromFileAsync(string fileName);
    public Task<string> LoadFromUrlAsync(string url);
}