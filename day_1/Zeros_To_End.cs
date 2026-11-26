using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace Stringcode.day_1
{
    public class Zeros_To_End
    {
        
        // Question 2: Move Zeroes to the End 🟢

        // Move all zeroes to the end of an array while maintaining the relative order of the non-zero elements. Modify the array in place.
        // - Input: [0, 1, 0, 3, 12, 0, 5]
        // - Expected output: [1, 3, 12, 5, 0, 0, 0]

        public static List<int> move_zeros_to_end(List<int> array)
        {
            
            List<int> zeros = new List<int>();

            for(int i = 0; i < array.Count; i++)
            {
                
                if(array[i] == 0)
                {
                    
                    zeros.Add(array[i]);

                    array.Remove(array[i]);

                }
                
            }

            for(int i = 0; i < zeros.Count; i++)
            {
                
                array.Add(zeros[i]);

            }

            return array;

        }



    }
}