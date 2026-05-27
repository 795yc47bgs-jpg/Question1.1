internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the structure of a C# Program Demo! \nEnter your name: ");
        string name = Console.ReadLine();
        Console.WriteLine("Hello, " + name + "!");

        if (!string.IsNullOrEmpty(name))
        {
            Console.WriteLine("Program Structure Demonstrated:\n");
            Console.WriteLine("1. using System : imports functionality\n2. namespace : organizes code\n3. class Program : container for code");
            Console.WriteLine("4. Main() : entry point of the program \n5. Comments : explain logic and documentation");
            Console.WriteLine("\n\nProgram executed Successfully!");
        }
        else
        {
            Console.WriteLine("You did not enter a name.");
        }
        Console.ReadLine();
    }
}