using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SkillAssessment.Task_2.ConnectionConfiguration;
using SkillAssessment.Task_2.Models;
using SkillAssessment.Task_2.Services;

namespace SkillAssessment.Task_2.Services;

public class PilotService
{
    SwapiDataService _swapiDataService = new SwapiDataService();

    public async Task<List<Person>> GetAllPilotsAsync()
    {
        List<Person> response = await _swapiDataService.GetManyAsync<Person>("people/");        // Get all people from SWAPI

        if (response == null || !response.Any())
        {
            Console.WriteLine("No pilots found.");
            return new List<Person>();
        }
        response = response.Where(p => p.Starships != null && p.Starships.Any()).ToList();      //to make sure we only return pilots, not regular people

        var homeworldTasks = response                           //optimizing homeworld fetching by using a task for each pilot
        .Where(p => p.Homeworld != null)
        .Select(async p =>
        {
            var planet = await _swapiDataService.GetOneAsync<Planet>(p.Homeworld);  //fetching homeworld for each pilot
            if (planet != null)
                p.Homeworld = planet.Name;      //assigning homeworld name to the pilots homeworld property
        });

        await Task.WhenAll(homeworldTasks);

        return response;
    }

    public async Task<List<Person>> GetPilotsFromPlanetAsync()
    {
        string planetName = "Kashyyyk";         //hardcoding planet name for simplicity, can be made dynamic if needed

        var pilotsFromPlanet = await GetAllPilotsAsync();

        pilotsFromPlanet = pilotsFromPlanet.Where(p => p.Homeworld == planetName).ToList(); // filtering pilots from the specified planet

        if (!pilotsFromPlanet.Any())
        {
            Console.WriteLine($"No pilots found from {planetName}.");
            return new List<Person>();
        }

        Console.WriteLine($"\n{pilotsFromPlanet.Count} pilots found from {planetName}.\n");
        return pilotsFromPlanet;
    }
}