using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace PalindromeApp
{
    internal class PalindromeDetector
    {
        private string Reverse(string OriginalText)
        {
            string reversedText = string.Empty;

            for (int positionInString = OriginalText.Length - 1; positionInString >= 0; positionInString--)
            {
                reversedText = reversedText + OriginalText[positionInString];
            }
            return reversedText;
        }

        public bool IsPalindrome(string potentialPalindrome)       {
            {
                string reversedText = Reverse(potentialPalindrome);

                if (potentialPalindrome == reversedText)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
        }
    }
}
