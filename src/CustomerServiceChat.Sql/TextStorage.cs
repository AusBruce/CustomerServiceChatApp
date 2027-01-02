using System.Globalization;

namespace CustomerServiceChat.Sql;

// D5 counts text elements. A valid grapheme can span many UTF-16 code units.
internal static class TextStorage
{
    internal static string? WithinLimit(string? value, int limit)
    {
        if (value is not null && new StringInfo(value).LengthInTextElements > limit)
            throw new ArgumentException("Text exceeds the permitted length.");
        return value;
    }
}
