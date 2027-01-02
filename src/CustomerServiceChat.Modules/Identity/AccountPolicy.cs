using System;
using System.Text;

namespace CustomerServiceChat.Modules.Identity;

public static class AccountPolicy
{
    public static bool ValidName(string? name) =>
        !string.IsNullOrWhiteSpace(name) && name.Trim().Length <= 256 && !HasControl(name);

    public static bool ValidPassword(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        int count = 0;
        foreach (var _ in value.EnumerateRunes())
            if (++count > 128) return false;
        return count >= 15;
    }

    public static bool ValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email) || HasControl(email)) return false;
        var address = email.Trim();
        if (address.Length > 256 || address.Normalize().ToUpperInvariant().Length > 256) return false;
        foreach (var ch in address)
            if (char.IsWhiteSpace(ch) || "<>(),;:[]\\\"".Contains(ch)) return false;
        int at = address.IndexOf('@');
        if (at < 1 || at != address.LastIndexOf('@') || address.StartsWith('.') ||
            address[at - 1] == '.' || address.Contains("..", StringComparison.Ordinal)) return false;
        string[] labels = address[(at + 1)..].Split('.');
        foreach (var label in labels)
        {
            if (label.Length is 0 or > 63 || label.StartsWith('-') || label.EndsWith('-')) return false;
            foreach (var ch in label)
                if (!char.IsLetterOrDigit(ch) && ch != '-') return false;
        }
        return labels.Length >= 2;
    }

    private static bool HasControl(string value)
    {
        foreach (var ch in value)
            if (char.IsControl(ch)) return true;
        return false;
    }
}
