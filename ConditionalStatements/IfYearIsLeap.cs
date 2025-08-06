namespace ConditionalStatements;

/**
 * Given a year as integer, write a method that checks if year is leap.
 */
public class IfYearIsLeap : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("IfYearIsLeap(2016) -> " + IsLeapYear(2016));
        Console.WriteLine("IfYearIsLeap(2018) -> " + IsLeapYear(2018));
    }

    public static bool IsLeapYear(int year)
    {
        return DateTime.IsLeapYear(year);
    }
}
