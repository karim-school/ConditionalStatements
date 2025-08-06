namespace ConditionalStatements;

/**
 * Given an integer, write a method that checks if it is even.
 */
public class IfNumberIsEven : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("IfNumberIsEven(721)  -> " + IsEven(721));
        Console.WriteLine("IfNumberIsEven(1248) -> " + IsEven(1248));
    }

    public static bool IsEven(int a)
    {
        return (a & 1) == 0;
    }
}
