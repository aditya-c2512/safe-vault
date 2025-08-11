using System.Text.RegularExpressions;

namespace SafeVault.Utilities;

public class ValidationUtil
{
    public static bool IsValidInput(string input)
    {
        if (string.IsNullOrEmpty(input))
            return false; // reject empty or null strings

        // ^ start of string
        // [a-zA-Z0-9@#$]+ matches one or more allowed characters
        // $ end of string
        return Regex.IsMatch(input, @"^[a-zA-Z0-9@#$]+$");
    }
}