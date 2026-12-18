namespace FlowControl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Do a main while loop while exitProgram is false
            bool exitProgram = false;
            do
            {
                // Draw startmenu with options
                Console.Clear();
                Console.WriteLine("This is the main menu.\nSelect an option typing the prefix number and pressing enter.");
                Console.WriteLine("0. Exit");
                Console.WriteLine("1. Get ticket price for one person");
                Console.WriteLine("2. Get ticket price for multiple persons");
                Console.WriteLine("3. Repeat what I say 10 times");
                Console.WriteLine("4. Print the 3rd word in my sentence");

                // Read selected option and execute it if matches else gives error message
                string? input = Console.ReadLine();
                switch (input)
                {
                    case "0":
                        // Exit the program by ending main while loop by exitProgram to true
                        exitProgram = true;
                        break;
                    case "1":
                        // Add variables for validatiion and captured input for person
                        bool validInput = false;
                        int age = 0;
                        // Clear console and ask for person age
                        Console.Clear();
                        Console.WriteLine("Type the person age:");
                        // Ask for person age until an valid int above 0 age has been entered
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
                        // Write out price age inputed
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
                        // Print that a key pressed is need to go back so one gets time see summary before heding back
                        Console.WriteLine("Press any key to go back.");
                        Console.ReadKey();
                        break;
                    case "2":
                        // Add variables for validatiion and captured input for
                        bool validAmount = false;
                        int amount = 0;
                        int totalPrice = 0;
                        // Clear console and ask for how many persons there is
                        Console.Clear();
                        Console.WriteLine("Type how many persons:");
                        // Ask for amount of person until an valid int above 0 age has been entered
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
                        // Create a for loop that loop amount person inputed asking for their age
                        for (int i = 0; i < amount; i++)
                        {
                            // Add variables for validatiion and captured input for the current person
                            bool validAgeInput = false;
                            int currentAge = 0;
                            // Ask age for current persom
                            Console.WriteLine($"Type the person {i + 1} age:");
                            // Get input for current person until a valid int above 0 is inputed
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
                            // Add current person age price to the total Price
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
                        // Print the amount of person and the total price
                        Console.WriteLine($"Amount of persons: {amount}");
                        Console.WriteLine($"Total price: {totalPrice}sek");
                        // Print that a key pressed is need to go back so one gets time see summary before heding back
                        Console.WriteLine("Press any key to go back.");
                        Console.ReadKey();
                        break;
                    case "3":
                        // Add variables for validatiion and captured input for repeting text
                        bool validRepeatAmount = false;
                        string? repeatInput;
                        // Clear console and ask for what text to repeat 10 times
                        Console.Clear();
                        Console.WriteLine("Type what will be repeated 10 times:");
                        // Get text to repeat until something has been filled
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
                        // Print the text 10 times on a line
                        int repeatAmount = 10;
                        for (int i = 0; i < repeatAmount; i++)
                        {
                            Console.Write($"{i + 1}. {repeatInput}");
                            if (i < repeatAmount-1)
                            {
                                Console.Write(", ");
                            }
                        }
                        // Print that a key pressed is need to go back so one gets time see summary before heding back
                        Console.WriteLine("\nPress any key to go back.");
                        Console.ReadKey();
                        break;
                    case "4":
                        // Add variables for validatiion and captured input for repeting text
                        bool validSentenceAmount = false;
                        string[] words;
                        // Clear console and ask for a sentence with at least 3 words
                        Console.Clear();
                        Console.WriteLine("Type a sentece with 3 words at least:");
                        // Get a an input until it has 3 words in it at least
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
                                Console.WriteLine("Type a sentence with 3 word at least.");
                            }
                        }
                        while (!validSentenceAmount);
                        // Print out the 3rd words
                        Console.WriteLine($"The words in the sentece is \"{words[2]}\"");
                        // Print that a key pressed is need to go back so one gets time see summary before heding back
                        Console.WriteLine("\nPress any key to go back.");
                        Console.ReadKey();
                        break;
                    // In case no valid option was given print error message
                    default:
                        Console.WriteLine("Invalid input try again.");
                        break;
                }
            }
            while (!exitProgram);
        }
    }
}
