namespace ConditionalStatements;

/**
 * Given an integer, write a method that returns its absolute value.
 */
public class AbsoluteValue : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("AbsoluteValue(6832) -> " + absWrapper(6832));
        Console.WriteLine("AbsoluteValue(-392) -> " + absWrapper(-392));
    }

    public static int absWrapper(int a)
    {
        return int.Abs(a);
    }
}
