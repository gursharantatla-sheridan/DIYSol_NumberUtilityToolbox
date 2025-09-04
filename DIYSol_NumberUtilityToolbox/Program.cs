namespace DIYSol_NumberUtilityToolbox
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n===== Number Operations Menu =====\n");
                Console.WriteLine("1 - Check if a number is Prime");
                Console.WriteLine("2 - Reverse a number");
                Console.WriteLine("3 - Get sum of digits");
                Console.WriteLine("4 - Exit");

                Console.Write("Enter your choice (1-4): ");
                if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > 4)
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                    continue;
                }

                if (choice == 4)
                {
                    Console.WriteLine("Exiting program... Goodbye!");
                    break;
                }

                Console.Write("\nEnter a number: ");
                if (!int.TryParse(Console.ReadLine(), out int num))
                {
                    Console.WriteLine("Invalid input. Please enter a valid integer.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        if (IsPrime(num))
                            Console.WriteLine($"{num} is a prime number");
                        else
                            Console.WriteLine($"{num} is NOT a prime number");
                        break;

                    case 2:
                        Console.WriteLine($"\nReversed number: {ReverseNumber(num)}");
                        break;

                    case 3:
                        Console.WriteLine($"\nSum of digits: {GetDigitSum(num)}");
                        break;
                }
            }
        }

        // Method 1: Check if a number is prime
        public static bool IsPrime(int num)
        {
            if (num <= 1)
                return false;

            for (int i = 2; i <= num / 2; i++)
            {
                if (num % i == 0)
                    return false;
            }

            return true;
        }

        // Method 2: Reverse the digits of a number
        public static int ReverseNumber(int num)
        {
            int reversed = 0;

            while (num != 0)
            {
                int digit = num % 10;  // get the last digit
                reversed = reversed * 10 + digit;  // append it to the reversed number
                num /= 10;  // remove the last digit
            }

            return reversed;
        }

        // Method 3: Get the sum of all digits
        public static int GetDigitSum(int num)
        {
            int sum = 0;

            while (num != 0)
            {
                sum += num % 10;  // add the last digit to sum
                num /= 10;  // remove the last digit
            }

            return sum;
        }
    }
}
