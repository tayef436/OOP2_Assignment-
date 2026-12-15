using System.Text.RegularExpressions;

namespace ShopEase
{
    /// <summary>Small input-validation helpers (Lab 04). No MessageBox, no SQL here.</summary>
    public static class Validator
    {
        public static bool IsEmpty(string text)
        {
            return string.IsNullOrWhiteSpace(text);
        }

        public static bool HasMinLength(string text, int min)
        {
            return text != null && text.Trim().Length >= min;
        }

        // 3-30 characters: letters, digits and underscore only
        public static bool IsValidUsername(string text)
        {
            return text != null && Regex.IsMatch(text.Trim(), @"^[A-Za-z0-9_]{3,30}$");
        }

        public static bool IsValidEmail(string text)
        {
            return text != null && Regex.IsMatch(text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        // Bangladesh mobile number: 01XXXXXXXXX (11 digits)
        public static bool IsValidPhone(string text)
        {
            return text != null && Regex.IsMatch(text.Trim(), @"^01[0-9]{9}$");
        }
    }
}
