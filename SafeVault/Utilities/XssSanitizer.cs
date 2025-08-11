using System;
using System.Text.RegularExpressions;

namespace SafeVault.Utilities;

public class XssSanitizer
{
    public static string RemoveXss(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        string sanitized = input;

        // Remove script tags and content
        sanitized = Regex.Replace(sanitized, @"<script.*?>.*?</script>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);

        // Remove HTML event handlers (onclick, onerror, etc.)
        sanitized = Regex.Replace(sanitized, @"on\w+\s*=\s*(['""]).*?\1", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);

        // Remove javascript: and vbscript: protocols
        sanitized = Regex.Replace(sanitized, @"(javascript|vbscript):", "", RegexOptions.IgnoreCase);

        // Remove iframe, embed, object tags
        sanitized = Regex.Replace(sanitized, @"<(iframe|embed|object).*?>.*?</\1>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);

        // Optionally, strip all HTML tags (uncomment if needed)
        // sanitized = Regex.Replace(sanitized, @"<.*?>", "");

        return sanitized;
    }
}
