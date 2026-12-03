using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Stringcode.day_3
{
    public class Valid_Anagram
    {
        
        // Question 8: Valid Anagram 
        // Determine whether two strings contain exactly the same characters with the same frequencies.

        // Input: s = "listen", t = "silent"
        // Expected output: true

        public static bool check_validity_anagram(string f_s, string s_s)
        {
            
            bool isValid_p = false;

            if(f_s.Length != s_s.Length)
            {
                
                return isValid_p;

            }

            Dictionary<char, int> f_s_char_count = new();

            Dictionary<char, int> s_s_char_count = new();

            for(int i = 0; i < f_s.Length; i++){

                if(f_s_char_count.ContainsKey(f_s[i])){

                    f_s_char_count[f_s[i]]++;

                } else {

                    f_s_char_count[f_s[i]] = 1;

                }

            }

            for(int i = 0; i < s_s.Length; i++){

                if(s_s_char_count.ContainsKey(s_s[i])){

                    s_s_char_count[s_s[i]]++;

                } else {

                    s_s_char_count[s_s[i]] = 1;

                }

            }

            foreach(var entry in f_s_char_count){

                if(!s_s_char_count.ContainsKey(entry.Key)){

                    isValid_p = false;
                    
                    break;

                }

                if(f_s_char_count[entry.key] != s_s_char_count[entry.Key]){

                    isValid_p = false;

                    break;

                } else {

                    isValid_p = true;

                }

            }

            return isValid_p;

        }

    }
}