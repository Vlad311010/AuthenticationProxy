namespace App.Extensions
{
    internal static class StringExtensions
    {
        public static string LowerNormalized(this string str)
        {
            return str.Trim().ToLowerInvariant();
        }
    }
}
