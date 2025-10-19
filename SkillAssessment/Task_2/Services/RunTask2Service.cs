using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillAssessment.Task_2.Services;

public class RunTask2Service
{
    public static async Task RunTask2()
    {
        StarshipService _starshipService = new StarshipService(); //injecting starship service

        Console.WriteLine("\n\n\nStarships with pilots from Kashyyyk:\n");

        var response = await _starshipService.GetStarshipsWithPilotsFromPlanetAsync();  //hardcoded Kashyyyk for simplicity, ofc can be dynamic

        foreach (var ship in response)
            Console.WriteLine($"{ship.Name} - {string.Join(", ", ship.Pilots)}");       // join is needed to print pilots names instead of the urls
    }
}