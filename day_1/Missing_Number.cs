using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Stringcode.day_1
{
    public class Missing_Number
    {
        
        // Question 3: Find the Missing Number 🟢

        // Given an array containing distinct numbers from 0 to n, identify the single missing number.
        // - Input: [3, 0, 1, 4, 5]
        // - Expected output: 2

        public static void locate_missing_num(List<int> array)
        {
            
            for(int i = 0; i < array.Max(); i++)
            {
                
                if(!array.Contains(i))
                {
                    
                    Console.WriteLine(i);

                    break;

                }

            }

        }

        //Sir, I did it this way, because the questoin guarantees that the array starts from 0, 
        // and I didn't know what to return when there isn't any missing number

    }
}