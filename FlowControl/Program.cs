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
                Console.WriteLine("2. Get ticket price for multiple persons");
                Console.WriteLine("3. Repeat what I say 10 times");
                Console.WriteLine("4. Print the 3rd word in my sentence");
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
                    case "2":
                        Console.Clear();
                        bool validAmount = false;
                        int amount = 0;
                        int totalPrice = 0;
                        Console.WriteLine("Type how many persons:");
                        do
                        {
                            string? amountInput1 = Console.ReadLine();
                            if (int.TryParse(amountInput1, out amount))
                            {
                                if (amount > 0)
                                {
                                    validAmount = true;
                                }
                                else
                                {
                                    Console.WriteLine("Amount must be a positive number");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid input try again.");
                            }

                        }
                        while (!validAmount);

                        for (int i = 0; i < amount; i++)
                        {
                            bool validAgeInput = false;
                            int currentAge = 0;
                            Console.WriteLine($"Type the person {i + 1} age:");
                            do
                            {
                                string? ageInput = Console.ReadLine();
                                if (int.TryParse(ageInput, out currentAge))
                                {
                                    if (currentAge > 0)
                                    {
                                        validAgeInput = true;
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
                            while (!validAgeInput);
                            if (currentAge < 20)
                            {
                                totalPrice += 80;
                            }
                            else if (currentAge > 64)
                            {
                                totalPrice += 90;
                            }
                            else
                            {
                                totalPrice += 120;
                            }
                        }

                        Console.WriteLine($"Amount of persons: {amount}");
                        Console.WriteLine($"Total price: {totalPrice}sek");
                        Console.WriteLine("Press any key to go back.");
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.Clear();
                        bool validRepeatAmount = false;
                        Console.WriteLine("Type what will be repeated 10 times:");
                        string? repeatInput;
                        do
                        {
                            repeatInput = Console.ReadLine();
                            if (!repeatInput.IsWhiteSpace())
                            {
                                validRepeatAmount = true;
                            }
                            else
                            {
                                Console.WriteLine("Invalid input try again.");
                            }
                        }
                        while (!validRepeatAmount);
                        int repeatAmount = 10;
                        for (int i = 0; i < repeatAmount; i++)
                        {
                            Console.Write($"{i + 1}. {repeatInput}");
                            if (i < repeatAmount-1)
                            {
                                Console.Write(", ");
                            }
                        }
                        Console.WriteLine("\nPress any key to go back.");
                        Console.ReadKey();
                        break;
                    case "4":
                        Console.Clear();
                        bool validSentenceAmount = false;
                        Console.WriteLine("Type a sentece with 3 words at least:");
                        string[] words = [];
                        do
                        {
                            string? sentenceInput = Console.ReadLine() ?? "";
                            words = sentenceInput.Split(' ');
                            if (words.Length >= 3)
                            {
                                validSentenceAmount = true;
                            }
                            else
                            {
                                Console.WriteLine("Invalid input try again.");
                            }
                        }
                        while (!validSentenceAmount);
                        Console.WriteLine($"The words in the sentece is \"{words[2]}\"");
                        Console.WriteLine("\nPress any key to go back.");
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
