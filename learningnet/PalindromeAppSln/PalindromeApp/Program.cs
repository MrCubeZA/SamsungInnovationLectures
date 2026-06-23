namespace PalindromeApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userInput = string.Empty;
            string exitClause = "/exit";

            while (userInput != exitClause)
            {
                Console.WriteLine("Enter a word to check if it's a Palindrome: ");
                userInput = Console.ReadLine();

                if(userInput == exitClause)
                {
                    break;
                }

                PalindromeDetector detector = new PalindromeDetector();

                bool palindromDecision = detector.IsPalindrome(userInput);

                Console.WriteLine($"{userInput} -> {palindromDecision}");
            }
        }


    }
    }

