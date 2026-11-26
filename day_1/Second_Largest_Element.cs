using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Stringcode
{

    public class Second_Largest_Element
    {

        // Question 1: Find the Second Largest Element 🟢

        // Given an integer array, return the second-largest distinct element without sorting the array.
        // - Input: [10, 5, 20, 8, 20, 15]
        // - Expected output: 15

        public static int locate_sec_largest(List<int> array)
        {
            
            List<int> non_distinct = new List<int>();

            for(int i = 0; i < array.Count; i++)
            {

                if (!non_distinct.Contains(array[i]))
                {
                    
                    non_distinct.Add(array[i]);

                }

            }

            int max;
            
            if(non_distinct.Count > 0)
            {
                
                max = non_distinct.Max();

            } else return 0;

            if(non_distinct.Count > 1)
            {
                
                non_distinct.Remove(max);

            } else return max;

            max = non_distinct.Max();

            return max;

        }
                
    }

}