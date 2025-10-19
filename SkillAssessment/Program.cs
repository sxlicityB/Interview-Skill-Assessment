using SkillAssessment.Task_1.Services;
using System.Text.Json;
using System;
using SkillAssessment;
using SkillAssessment.Task_2.ConnectionConfiguration;
using SkillAssessment.Task_2.Services;
using SkillAssessment.Task_2.Models;
using SkillAssessment.Task_3.Services;
using SkillAssessment.Task_3.Models;

// I decided to use a single Program.cs file for simplicity, but in a real-world application, it would be better to separate tasks into different files or classes
//also I decided tio apply SOLID principles and Dependency Injection where possible, so I created services for each task
//imo this is a good practice for maintainability and testability of the code

// Task 1: Print Duplicates in a Random Array:

//====================================================================================================================================
// Task 2: Fetch Data from SWAPI and return starships with pilots from Kashyyyk:

//====================================================================================================================================
// Task 3: display crew members that could have gotten infected by the virus:

while (true)
{
    Console.Clear();
    Console.WriteLine("=== Choose a task to run ===");
    Console.WriteLine("1 - Run Task 1: Print Duplicates in a Random Array");
    Console.WriteLine("2 - Run Task 2: Fetch Data from SWAPI and return starships with pilots from Kashyyyk");
    Console.WriteLine("3 - Run Task 3: display crew members that could have gotten infected by the virus:");
    Console.WriteLine("0 - Exit the program");
    Console.Write("Select a task to run: ");

    string choice = Console.ReadLine() ?? string.Empty; // handling null input

    switch (choice)
    {
        case "1":
            RunTask1Service.RunTask1();
            Console.WriteLine("\nPress any key to return to the menu...");  //so user has time to read the output
            Console.ReadKey();
            Console.Clear();
            break;

        case "2":
            await RunTask2Service.RunTask2(); // RunTask2Service is an async method, so we need to await it
            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey();
            Console.Clear();
            break;

        case "3":
            RunTask3Service.RunTask3();
            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey();
            Console.Clear();
            break;

        case "0":
            Console.WriteLine("Goodbye!");
            return;

        default:
            Console.WriteLine("Invalid input. Please enter 1, 2, 3, or 0.");
            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey();
            Console.Clear();
            break;
    }
}