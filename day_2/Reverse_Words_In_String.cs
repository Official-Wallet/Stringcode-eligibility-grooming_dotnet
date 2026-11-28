using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Stringcode.day_2
{
    public class Reverse_Words_In_String
    {
        
        // Question 4: Reverse the Words in a String 🟡

        // Reverse the order of words in a sentence without reversing the individual characters
        // of each word. Remove unnecessary spaces.
        // Input: "  I love learning C#  "
        // Expected output: "C# learning love I"

        public static string reverse_string(string strng)
        {
            
            string str = strng.Trim();

            string word = "";

            string whitespace = "";

            string newString = "";

            for(int i = str.Length - 1; i >= 0; i--)
            {
                
                if(str[i] != ' ')
                {
                    
                    word += str[i];

                    whitespace = "";

                } else if(str[i] == ' ')
                {
                    
                    if(whitespace == "")
                    {
                        
                        for(int j = word.Length - 1; j >= 0; j--)
                        {
                            
                            newString += word[j];

                        }

                        word = "";

                        whitespace = " ";

                        newString += " ";

                    }

                }

            }

            for(int i = word.Length - 1; i >= 0; i--)
            {
                
                newString += word[i];

            }

            return newString;

        }

    }

}