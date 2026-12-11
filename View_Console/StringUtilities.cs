using Model;

namespace View_Console
{
    internal static class StringUtilities
    {
        public static string GetString(bool condition, string ifTrue, string ifFalse)
        {
            return condition ? ifTrue : ifFalse;
        }
        public static string? NullOrString(string str)
        {
            return str == null || str.Length == 0 || str.IsWhiteSpace() ? null : str;
        }
        public static string[] StringList(string[] l)
        {
            if (l.Length == 1 && (l[0].Length == 0 || l[0].IsWhiteSpace())) return [];
            return l;
        }
        
    }
}
