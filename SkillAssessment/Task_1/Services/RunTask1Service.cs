using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillAssessment.Task_1.Services;

public class RunTask1Service     //for more readable Program.cs
{
    public static void RunTask1()
    {
        Console.WriteLine("Task 1: Print Duplicates in a Random Array:\n");

        int[] data = RandomArrayGeneratorService.GenerateRandomArray(); // generate random array with values between 1 and 1 million

        var finder = new DuplicatesLookupService();
        var duplicates = finder.FindDuplicates(data);

        Console.WriteLine("Found duplicates:");
        foreach (var dup in duplicates.Take(10)) //too many duplicates can be found so I limited the output to 10
            Console.WriteLine(dup);
    }
}