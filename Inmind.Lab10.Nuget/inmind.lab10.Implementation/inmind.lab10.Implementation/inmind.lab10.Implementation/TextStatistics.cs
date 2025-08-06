using inmind.lab10.TextFormatterService;

namespace inmind.lab10.Implementation;

public class TextStatistics : ITextStatistics
{
    public int CountWordsAsync(string text)
    {
        var words = text.Split(' ', '-', '_');
        return words.Length;
    }

    public int CountCharactersAsync(string text)
    {
        var words = text.Split(' ');
        var sum = 0;
        foreach (var w in words)
        {
            sum += w.Length;
        }
        return sum;
    }

    public string MostCommonWordAsync(string text)
    {
        var words = text.Split(' ', '-', '_');
        var commonWord = words
            .GroupBy(word => word)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault()?.Key ?? string.Empty;
        
        return commonWord;
        
    }

    public string LeastCommonWordAsync(string text)
    {
        var words = text.Split(' ', '-', '_');
        var leastCommonWord = words
            .GroupBy(word => word)
            .OrderBy(g => g.Count())
            .FirstOrDefault()?.Key ?? string.Empty;
        
        return leastCommonWord;
    }
}