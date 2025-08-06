using inmind.lab10.Implementation;
using inmind.lab10.TextFormatterService;
using Xunit;

namespace TespAPI.Tests;

public class TextTests
{
    private readonly ITextFormatter _textFormatter;
    private readonly ITextStatistics _textStatistics;
    private readonly ITextInput _textInput;

    public TextTests()
    {
        _textFormatter = new TextFormatter();
        _textStatistics = new TextStatistics();
        _textInput = new TextInput();
    }

    [Fact]
    public void ToCamelCase_ShouldReturnCamelCase()
    {
        var result = _textFormatter.ToCamelCase("hello world test");
        Assert.Equal("helloWorldTest", result);
    }

    [Fact]
    public void ToPascalCase_ShouldReturnPascalCase()
    {
        var result = _textFormatter.ToPascalCase("hello world test");
        Assert.Equal("HelloWorldTest", result);
    }

    [Fact]
    public void ToSnakeCase_ShouldReturnSnakeCase()
    {
        var result = _textFormatter.ToSnakeCase("hello world test");
        Assert.Equal("hello_world_test", result);
    }

    [Fact]
    public void ToKebabCase_ShouldReturnKebabCase()
    {
        var result = _textFormatter.ToKebabCase("hello world test");
        Assert.Equal("hello-world-test", result);
    }
    
    [Fact]
    public async Task CountWordsAsync_ShouldReturnCorrectCount()
    {
        var result = _textStatistics.CountWordsAsync("hi hi hi");
        Assert.Equal(3, result);
    }
    
    [Fact]
    public async Task CharactersWordsAsync_ShouldReturnCorrectCount()
    {
        var result = _textStatistics.CountCharactersAsync("hi hi hi");
        Assert.Equal(6, result);
    }

    [Fact]
    public async Task MostCommonWordAsync_ShouldReturnMostCommon()
    {
        var result = _textStatistics.MostCommonWordAsync("hi hi bye");
        Assert.Equal("hi", result);
    }
    [Fact]
    public async Task LeastCommonWordAsync_ShouldReturnLeastCommon()
    {
        var result = _textStatistics.LeastCommonWordAsync("hi hi bye");
        Assert.Equal("bye", result);
    }
    
    [Fact]
    public async Task LoadFromFileAsync_ShouldReturnFileContent()
    {

        var result = await _textInput.LoadFromFileAsync("C:\\Users\\Lenovo\\InMindAcademy\\Inmind.Lab10.Nuget\\inmind.lab10.Test\\test file.txt");

        Assert.Contains("test file", result);

    }
    [Fact]
    public async Task LoadFromUrlAsync_ShouldReturnContent()
    {
        var result = await _textInput.LoadFromUrlAsync("https://raw.githubusercontent.com/dotnet/aspnetcore/main/README.md");

        Assert.Contains("ASP.NET", result);
    }
}
