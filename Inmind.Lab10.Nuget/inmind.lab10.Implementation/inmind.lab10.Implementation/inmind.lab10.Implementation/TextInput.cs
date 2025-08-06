using inmind.lab10.TextFormatterService;

namespace inmind.lab10.Implementation;

public class TextInput : ITextInput
{
    public async Task<string> LoadFromFileAsync(string fileName)
    {
        return await File.ReadAllTextAsync(fileName);
    }

    public async Task<string> LoadFromUrlAsync(string url)
    {
        using var httpClient = new HttpClient();
        return await httpClient.GetStringAsync(url);
    }
}