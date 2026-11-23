using System.Text;

namespace BrilliantSystem.Application.Utitly
{
    /// <summary>
    /// Guards single-line text fields (names, titles, codes...) against data
    /// pasted/imported with embedded line breaks. A CR/LF inside a name makes
    /// every Excel export render the row on two lines, so values are flattened
    /// to one trimmed line before they are stored or displayed.
    /// </summary>
    public static class TextInput
    {
        public static string SingleLine(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;

            var builder = new StringBuilder(value.Length);
            var previousWasSpace = false;

            foreach (var ch in value)
            {
                var current = ch is '\r' or '\n' or '\t' or '\u00A0' ? ' ' : ch;

                if (current == ' ')
                {
                    if (previousWasSpace) continue;
                    previousWasSpace = true;
                }
                else
                {
                    previousWasSpace = false;
                }

                builder.Append(current);
            }

            return builder.ToString().Trim();
        }
    }
}
