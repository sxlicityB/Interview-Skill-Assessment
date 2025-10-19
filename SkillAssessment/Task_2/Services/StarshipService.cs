using SkillAssessment.Task_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillAssessment.Task_2.Services;

public class StarshipService
{
    SwapiDataService _swapiDataService = new SwapiDataService();
    PilotService _pilotService = new PilotService();

    public async Task<List<Starship>> GetAllStarshipsAsync()
    {
        List<Starship> response = await _swapiDataService.GetManyAsync<Starship>("starships/"); // Fetching all starships from the SWAPI

        if (response == null || !response.Any())
        {
            Console.WriteLine("No starships found.");
            return new List<Starship>();
        }

        response = response.Where(s => s.Pilots != null && s.Pilots.Any()).ToList();    //to make sure we only return ships with pilots

        return response;
    }

    public async Task<List<Starship>> GetStarshipsWithPilotsFromPlanetAsync()
    {
        string planetName = "Kashyyyk"; // again, hardcoding planet name for simplicity, can be made dynamic if needed

        var allStarships = await GetAllStarshipsAsync();

        var kashyyykPilots = await _pilotService.GetPilotsFromPlanetAsync(); // utilizing pilot service method

        var pilotMap = kashyyykPilots.ToDictionary(p => p.Url, p => p.Name);    // mapping names to urls

        var result = new List<Starship>();

        foreach (var starship in allStarships)
        {
            var matchingPilotUrls = starship.Pilots.Where(url => pilotMap.ContainsKey(url)).ToList();   // filtering pilots urls that are from Kashyyyk

            if (matchingPilotUrls.Any())        //making sure var is not empty
            {
                starship.Pilots = matchingPilotUrls.Select(url => pilotMap[url]).ToList(); ;  // updating starship pilots to only those from Kashyyyk
                result.Add(starship);
            }
        }
        if (!result.Any())
        {
            Console.WriteLine($"No starships found with pilots from {planetName}.");        //exiting early if no starships found
            return new List<Starship>();
        }
        Console.WriteLine($"{result.Count} starships found with pilots from {planetName}.");
        return result;
    }
}