namespace CSharpProj2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Prints out whatever is inside ()
            Console.WriteLine("Hello, Eric!");

            // take the user input and store it
            string userInput = Console.ReadLine();
            Console.WriteLine("You entered" + userInput);
            Console.ReadKey();  // hold the console to wait for key

        }
    }
}
