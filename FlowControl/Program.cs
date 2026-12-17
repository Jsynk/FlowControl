namespace FlowControl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool exitProgram = false;
            Console.WriteLine("This is the main menu.\nSelect an option typing the prefix number and pressing enter.");
            Console.WriteLine("0. Exit");
            do
            {
                string? input = Console.ReadLine();
                switch (input)
                {
                    case "0":
                        exitProgram = true;
                        break;
                    default:
                        Console.WriteLine("Invalid input try again.");
                        break;
                }
            }
            while (!exitProgram);
        }
    }
}
