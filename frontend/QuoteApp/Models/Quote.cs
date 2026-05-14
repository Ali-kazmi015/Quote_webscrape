namespace QuoteApp.Models;

public class Quote
{
    // These MUST match the names in your Python dictionary (text, author, tags)
    public string Text { get; set; } = "";
    public string Author { get; set; } = "";
    public List<string> Tags { get; set; } = new();
}