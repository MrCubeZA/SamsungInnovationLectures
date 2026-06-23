using System.Runtime.InteropServices;

namespace Backwards_Translator
{
    internal class Program
    {
        string Reverse(string originalText)
        { 

        static void Main(string[] args)
        {
            string originalText = Console.ReadLine();
            string reversedText = string.Empty;
            for (int j = originalText.Length - 1; j >= 0; j--)
            {
                reversedText = reversedText + originalText [j];
            }

            Console.WriteLine();

            Console.WriteLine($"The reversed text is:  {reversedText}");
        }
    }
}
