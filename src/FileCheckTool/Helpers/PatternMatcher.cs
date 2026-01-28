
using System.Text.RegularExpressions;
namespace FileCheckTool.Helpers
{
    public static class PatternMatcher
    {
        public static bool IsMatch(string fileName, string pattern, bool caseSensitive=false)
        {
            string regexPattern = "^" + Regex.Escape(pattern).Replace("\\*", ".*").Replace("\\?", ".") + "$";
            var options = caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase;
            return Regex.IsMatch(fileName, regexPattern, options);
        }
    }
}
