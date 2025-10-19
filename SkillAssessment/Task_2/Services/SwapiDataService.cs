using SkillAssessment.Task_2.ConnectionConfiguration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;
using SkillAssessment.Task_2.Models;

namespace SkillAssessment.Task_2.Services;

public class SwapiDataService
{
    public async Task<List<T>?> GetManyAsync<T>(string? url)                                    // Method to return a list of object, designed to return both starships and pilots
    {                                                                                           //although can be used for any other object that is deserialized to a list (if app was to be scaled)
        try
        {
            var httpClient = HttpClientFactory.CreateUnsafeHttpClient();
            string? appendedUrl = HttpClientFactory.GetBaseUrl() + url;                                  //appends the base url to the url passed in

            List<T> allResponses = new();                                                //list to hold all responses

            while (!string.IsNullOrEmpty(appendedUrl))
            {
                var response = await httpClient.GetAsync(appendedUrl);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Request failed with status code: {response.StatusCode}");
                    return null;
                }

                var page = await response.Content.ReadFromJsonAsync<SwapiResponse<T>>();        //to return a list of objects instead of a single response object
                                                                                                //to iterate thorugh all the pages of the response
                if (page == null || page.Results == null || !page.Results.Any())
                {
                    Console.WriteLine("No results found.");
                    return null;
                }

                allResponses.AddRange(page.Results);                                        //add the results of the current page to the list

                appendedUrl = page.Next;                                                   //get the next page url from the response
            }

            return allResponses;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Request error: {ex.Message}");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
            return null;
        }
    }

    public async Task<T?> GetOneAsync<T>(string? url)                                                  // to return a single object, designed to return a single planet for homeworld prop
    {
        try
        {
            using var httpClient = HttpClientFactory.CreateUnsafeHttpClient();  // defining http client to use for the request
            var response = await httpClient.GetAsync(url);  //get request to the url

            if (!response.IsSuccessStatusCode)  // checking if the response is successful
            {
                Console.WriteLine($"Request failed with status code: {response.StatusCode}");
                return default;
            }

            return await response.Content.ReadFromJsonAsync<T>();   // deserializing the response content to the specified type
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Request error: {ex.Message}");
            return default;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
            return default;
        }
    }
}