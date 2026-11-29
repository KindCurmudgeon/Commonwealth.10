namespace Commonwealth.Shared.Utilities;

public static partial class Utilities
{
    public static string Pluralize(this string singularForm, int howMany, string? pluralForm = null)
    {
        pluralForm ??= singularForm + "s";
        return howMany.ToString() + " " + ((howMany == 1) ? singularForm : pluralForm);
    }
    public static string ToOrdinal(this int number)
    {
        if (number <= 0) return number.ToString();

        // Handle 11th, 12th, 13th exceptions
        int lastTwoDigits = number % 100;
        if (lastTwoDigits is 11 or 12 or 13)
        {
            return $"{number}th";
        }

        // Standard suffix rules based on the last digit
        string suffix = (number % 10) switch
        {
            1 => "st",
            2 => "nd",
            3 => "rd",
            _ => "th"
        };

        return $"{number}{suffix}";
    }
}