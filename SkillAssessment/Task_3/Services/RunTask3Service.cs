using SkillAssessment.Task_3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillAssessment.Task_3.Services;

public class RunTask3Service
{
    public static void RunTask3()
    {
        CrewMemberService crewMemberService = new CrewMemberService();  //injecting service

        Task3Start:

        Console.WriteLine("\n\n\nCrew members that could have gotten infected by the virus:\n");

        CrewMember rootCrewMember = CrewMemberService.GetRootCrewMember(); // get the root crew member

        Console.Write("Input name of the crew member that got infected: ");
        string infectedName = Console.ReadLine() ?? string.Empty;

        var atRiskMembers = CrewMemberService.GetAtRiskCrewMembers(rootCrewMember, infectedName);

        if (atRiskMembers.Count == 0)
        {   //acccounting for bad inpput
            Console.WriteLine("Provided person wasn't found. Check name for spelling mistakes.");
            Console.WriteLine("Options:");
            Console.WriteLine("1. Try again");
            Console.WriteLine("2. Display all crew member names");
            Console.WriteLine("3. Exit Task 3");
            Console.Write("Choose an option: ");

            string option = Console.ReadLine() ?? string.Empty;

            switch (option)
            {
                case "1":
                    goto Task3Start;

                case "2":
                    Console.WriteLine("\n=== Crew Member List ===");

                    foreach (var member in rootCrewMember.CrewSubordinates)
                    {
                        Console.WriteLine(member.Name);
                        var subordinates = CrewMemberService.GetAllCrewSubordinates(rootCrewMember, member.Name);
                        foreach (var sub in subordinates)
                        {
                            Console.WriteLine($"  - {sub}");
                        }
                    }
                    Console.WriteLine("\nPress any key to try again...");
                    Console.ReadKey();
                    goto Task3Start;

                case "3":
                    return;

                default:
                    Console.WriteLine("Invalid input. Returning to menu...");
                    return;
            }
        }
        else
        {
            Console.WriteLine("At-risk crew members:");
            foreach (var member in atRiskMembers)
            {
                Console.WriteLine($"{member.Name},");
            }
        }
    }
}