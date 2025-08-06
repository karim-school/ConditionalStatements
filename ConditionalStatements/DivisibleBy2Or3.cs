namespace ConditionalStatements;

/**
 * Given two integers, write a method that returns their multiplication if they are both divisible by 2 or 3, otherwise returns thier sum.
 */
public class DivisibleBy2Or3 : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("DivisibleBy2Or3(15, 30) -> " + CheckDivisibleBy2Or3(15, 30));
        Console.WriteLine("DivisibleBy2Or3(2, 90)  -> " + CheckDivisibleBy2Or3(2, 90));
        Console.WriteLine("DivisibleBy2Or3(7, 12)  -> " + CheckDivisibleBy2Or3(7, 12));
    }

    public static int CheckDivisibleBy2Or3(int a, int b)
    {
        if ((IsDivisibleBy2(a) && IsDivisibleBy2(b)) || (IsDivisibleBy3(a) && IsDivisibleBy3(b)))
        {
            return a * b;
        }
        return a + b;
    }

    public static bool IsDivisibleBy2(int a)
    {
        return (a & 1) == 0;
    }
    
    public static bool IsDivisibleBy3(int a)
    {
        return a % 3 == 0;
    }
}
