namespace Tests;

static class TextLines
{
    public static string[] Of(string text) =>
        text.Replace("\r\n", "\n").Trim().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
