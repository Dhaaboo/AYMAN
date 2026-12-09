namespace AYMAN.Brain.Core.Services;

/// <summary>
/// Single source of truth for the user-facing database search commands.
/// Previously this prefix list was duplicated in three places.
/// </summary>
public static class SearchCommands
{
    public static readonly IReadOnlyList<string> Prefixes =
    [
        "search:",
        "search ",
        "raadi:",
        "raadi ",
        "ka raadi ",
        "find in database:"
    ];

    /// <summary>
    /// True when the content starts with a search command (even if the term is empty).
    /// </summary>
    public static bool IsCommand(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return false;

        return FindPrefix(content.TrimStart()) is not null;
    }

    /// <summary>
    /// Extracts the search term after a command prefix.
    /// Returns false when there is no command or the term is empty.
    /// </summary>
    public static bool TryGetTerm(string? input, out string term)
    {
        term = string.Empty;

        if (string.IsNullOrWhiteSpace(input))
            return false;

        var prefix = FindPrefix(input);

        if (prefix is null)
            return false;

        term = input[prefix.Length..].Trim();

        return term.Length > 0;
    }

    private static string? FindPrefix(string text) =>
        Prefixes.FirstOrDefault(prefix =>
            text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
}
