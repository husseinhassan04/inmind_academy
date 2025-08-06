namespace inmind.lab10.TextFormatterService;

public interface ITextStatistics
{
    public int CountWordsAsync(string text);
    public int CountCharactersAsync(string text);
    public string MostCommonWordAsync(string text);
    public string LeastCommonWordAsync(string text);
    
}