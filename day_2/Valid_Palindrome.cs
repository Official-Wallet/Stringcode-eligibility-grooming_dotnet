using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Stringcode.day_2
{
    public class Valid_Palindrome
    {

       // Question 5: Valid Palindrome 🟢
        // Determine whether a string reads the same forward and backward,
        // ignoring spaces, punctuation and letter casing.
        // Input: "A man, a plan, a canal: Panama"
        // Expected output: true 

        public static bool Palindrome(string strng)
        {
            
            string str = strng.Trim().ToLower();

            string p_m = ".,;:!?'\"`()[]{}<>/\\|-–—_=+*&%$#@^~…•·‚„“”‘’«»‹›¡¿‽‡†§¶©®™°¢£€¥₹₦";

            string p_s = "";

            string c_s = "";

            for(int i = 0; i < str.Length; i++)
            {
                
                if(p_m.Contains(str[i]) || str[i] == ' ')
                {
                    
                    continue;

                } else
                {
                    
                    p_s += str[i];

                }

            }

            for(int i = p_s.Length -1; i >= 0; i--)
            {
                
                c_s += p_s[i];

            }

            return p_s == c_s;

        }
        
    }
}