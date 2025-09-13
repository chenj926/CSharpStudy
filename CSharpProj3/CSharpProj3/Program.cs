namespace CSharpProj3
{
    internal class Program
    {
        /// <summary>
        /// this is the main
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // defining or setting up a var
            string petsName;

            petsName = "Milu";
            Console.WriteLine($"1st pet is {petsName}");

            petsName = "Milu2";
            Console.WriteLine($"2nd pet is {petsName}");

            Console.ReadKey();
        }
    }
}
