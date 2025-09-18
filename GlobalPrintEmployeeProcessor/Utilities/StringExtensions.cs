namespace GlobalPrintEmployeeProcessor.Utilities;

public static class StringExtensions
{
    public static bool IsInRange(this string letter, string start, string end)
    {
        if (string.IsNullOrEmpty(letter) || letter.Length != 1)
            return false;

        var upperLetter = letter.ToUpper();
        var upperStart = start.ToUpper();
        var upperEnd = end.ToUpper();

        return string.Compare(upperLetter, upperStart, StringComparison.Ordinal) >= 0 &&
               string.Compare(upperLetter, upperEnd, StringComparison.Ordinal) <= 0;
    }
}