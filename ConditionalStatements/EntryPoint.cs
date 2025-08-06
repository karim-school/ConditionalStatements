using System.Globalization;

namespace ConditionalStatements;

public class EntryPoint
{
    public static void Main(string[] args)
    {
        // Make sure string representations of decimal numbers are printed using '.' instead of ','
        CultureInfo.CurrentCulture = new CultureInfo("en-US");
        
        RunProject(typeof(AbsoluteValue));
        RunProject(typeof(DivisibleBy2Or3));
        RunProject(typeof(IfConsistsOfUppercaseLetters));
        RunProject(typeof(IfGreaterThanThirdOne));
        RunProject(typeof(IfNumberIsEven));
        RunProject(typeof(IfSortedAscending));
        RunProject(typeof(PositiveNegativeOrZero));
        RunProject(typeof(IfYearIsLeap));
    }

    public static void RunProject(Type type)
    {
        if (!typeof(SchoolProject).IsAssignableFrom(type))
        {
            throw new ArgumentException("type is not an instance of SchoolProject");
        }
        var projectInstance = type.GetConstructor([])?.Invoke([]);
        Console.WriteLine("--- " + type.Name);
        ((SchoolProject?)projectInstance)?.Run();
    }

    public abstract class SchoolProject
    {
        internal abstract void Run();
    }
}
