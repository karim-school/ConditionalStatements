namespace ConditionalStatements;

/**
 * Given an array of three integers, write a method that checks if they are sorted in ascending order.
 */
public class IfSortedAscending : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("IfSortedAscending([3, 7, 10])   -> " + IsSortedAscending([3, 7, 10]));
        Console.WriteLine("IfSortedAscending([74, 62, 99]) -> " + IsSortedAscending([74, 62, 99]));
    }

    public static bool IsSortedAscending(int[] integers)
    {
        if (integers.Length != 3) throw new ArgumentException("Must have 3 integers");
        var previous = integers[0];
        for (var i = 1; i < integers.Length; i++)
        {
            if (integers[i] < previous) return false;
            previous = integers[i];
        }
        return true;
    }
}
