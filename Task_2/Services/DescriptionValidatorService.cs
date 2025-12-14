namespace Task_2.Services;

public interface IDescriptionValidatorService
{
    bool HasProhibitedWords(string text);
}

public class DescriptionValidatorService : IDescriptionValidatorService
{
    private readonly List<string> _forbiddenWords = new()
    {
        "~",
        "HeavyGod",
        "&"
    };

    public bool HasProhibitedWords(string text)
    {
        return _forbiddenWords.Any(w => text.Contains(w, StringComparison.OrdinalIgnoreCase));
    }
}