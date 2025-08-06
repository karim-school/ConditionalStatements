namespace ConditionalStatements;

/**
 * Given an array of 3 integers, write a method that checks if multiplication or sum of two first numbers is greater than third one.
 */
public class IfGreaterThanThirdOne : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("IfGreaterThanThirdOne([2, 7, 12])   -> " + IsGreaterThanThirdElement([2, 7, 12]));
        Console.WriteLine("IfGreaterThanThirdOne([-5, -8, 50]) -> " + IsGreaterThanThirdElement([-5, -8, 50]));
    }

    public static bool IsGreaterThanThirdElement(int[] integers)
    {
        if (integers.Length != 3) throw new ArgumentException("Must have 3 integers");
        var a = integers[0];
        var b = integers[1];
        var c = integers[2];
        var added = a + b;
        var multiplied = a * b;
        return multiplied > c || added > c;
    }
}
