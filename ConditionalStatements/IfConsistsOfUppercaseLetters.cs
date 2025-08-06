namespace ConditionalStatements;

/**
 * Given a 3 characters long string, write a method that checks if it consists only of uppercase letters.
 */
public class IfConsistsOfUppercaseLetters : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("IfConsistsOfUppercaseLetters(\"xyz\") -> " + OnlyUpper("xyz"));
        Console.WriteLine("IfConsistsOfUppercaseLetters(\"DOG\") -> " + OnlyUpper("DOG"));
        Console.WriteLine("IfConsistsOfUppercaseLetters(\"L9#\") -> " + OnlyUpper("L9#"));
    }

    public static bool OnlyUpper(string text)
    {
        return text.All(char.IsUpper);
    }
}
