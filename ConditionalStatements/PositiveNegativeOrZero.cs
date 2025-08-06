namespace ConditionalStatements;

/**
 * Given a number, write a method that checks if it is positive, negative or zero.
 */
public class PositiveNegativeOrZero : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("PositiveNegativeOrZero(5.24) -> " + FormatPositiveNegativeOrZero(5.24f));
        Console.WriteLine("PositiveNegativeOrZero(0.0) -> " + FormatPositiveNegativeOrZero(0.0f));
        Console.WriteLine("PositiveNegativeOrZero(-994.53) -> " + FormatPositiveNegativeOrZero(-994.53f));
    }

    public static string FormatPositiveNegativeOrZero(float n)
    {
        if (n == 0) return "zero";
        return n > 0 ? "positive" : "negative";
    }
}
