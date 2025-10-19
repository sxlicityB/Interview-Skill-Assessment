using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillAssessment.Task_1.Services;

public class DuplicatesLookupService        // At first I wanted to use LINQ but after a little bit of reseaarch
{                                           //I found out that dictinary is few times faster so I went with it
    public IEnumerable<int> FindDuplicates(int[] data)
    {
        if (data == null || data.Length == 0)                          // Check if the input array is null or empty
            return Enumerable.Empty<int>();                            // Return an empty enumerable if no data is provided

        var counts = new Dictionary<int, int>();                        // uses key to save duplicate value
                                                                        //and value to save how many times it appears in the array
        foreach (var number in data)
        {
            if (counts.ContainsKey(number))                             // Check if the number already exists in the dictionary
            {
                counts[number]++;                                   // Increment the count for the number if it exists
            }
            else
            {
                counts[number] = 1;
            }
        }

        return counts.Where(kvp => kvp.Value > 1).Select(kvp => kvp.Key);   // return only the numbers that have a count greater than 1(duplicates)
    }
}