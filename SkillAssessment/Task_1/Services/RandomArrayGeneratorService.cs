using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillAssessment.Task_1.Services;

public static class RandomArrayGeneratorService
{
    public static int[] GenerateRandomArray()
    {
        int minValue = 1;                //fixed minimum value of 1
        int maxValue = 1000000;          //fixed maximum value of 1 million
        int size = 1000000;                     //fixed 1 million elements
        Random random = new Random();
        int[] array = new int[size];

        for (int i = 0; i < size; i++)
        {
            array[i] = random.Next(minValue, maxValue);
        }
        return array;
    }
}