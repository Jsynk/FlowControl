namespace FlowControl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool exitProgram = false;
            do
            {
                Console.Clear();
                Console.WriteLine("This is the main menu.\nSelect an option typing the prefix number and pressing enter.");
                Console.WriteLine("0. Exit");
                Console.WriteLine("1. Get ticket price for one person");
                string? input = Console.ReadLine();
                switch (input)
                {
                    case "0":
                        exitProgram = true;
                        break;
                    case "1":
                        bool validInput = false;
                        int age = 0;
                        Console.Clear();
                        Console.WriteLine("Type the person age:");
                        do
                        {
                            string? ageInput = Console.ReadLine();
                            if (int.TryParse(ageInput, out age))
                            {
                                if (age > 0)
                                {
                                    validInput = true;

                                }
                                else
                                {
                                    Console.WriteLine("Age must be a positive number");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid input try again.");
                            }

                        }
                        while (!validInput);
                        if (age < 20)
                        {
                            Console.WriteLine("Youth price: 80sek");
                        }
                        else if (age > 64)
                        {
                            Console.WriteLine("Retiree price: 90sek");
                        }
                        else
                        {
                            Console.WriteLine("Standard price: 120sek");
                        }
                        Console.WriteLine("Press any key to go back.");
                        Console.ReadKey();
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
