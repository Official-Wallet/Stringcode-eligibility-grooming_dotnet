using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Stringcode.day_2
{
    public class First_Non_Repeating_Chars
    {
        
        // Question 6: First Non-Repeating Character 🟢
        // Return the index of the first character that occurs exactly once in a string. Return -1 if none exists.
        // Input: "swiss"
        // Expected output: 1
        // Explanation: w is the first non-repeating character

        public static string first_non_repeating_char(string strng)
        {
            
            string str = strng.Trim();

            Dictionary<char, int> chars = new();

            foreach(char L in str)
            {

                if (chars.ContainsKey(L))
                {
                    
                    chars[L] += 1;

                } else
                {
                    
                    chars[L] = 1;

                }

            }

            foreach (var entry in chars)
            {
                
                if(entry.Value == 1)
                {
                    
                    return $"1 \n {entry.Key} is the first non-repeating character";
                    
                }

            }

            return "-1";

        }

    }
}