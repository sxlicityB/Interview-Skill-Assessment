using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using SkillAssessment.Task_3.HierarchyConfiguration;
using SkillAssessment.Task_3.Models;

namespace SkillAssessment.Task_3.Services;

public class CrewMemberService
{
    public static CrewMember GetRootCrewMember()
    {
        var root = HierarchyFactory.DefineHierarchy();
        return root;
    }

    public static void AssignSupervisors(CrewMember supervisor)
    {
        foreach (var subordinate in supervisor.CrewSubordinates)
        {
            subordinate.Supervisor = supervisor;    //adding immidiate supervisor to the subordinate
            AssignSupervisors(subordinate);         //recursively assigning supervisors to all subordinates
        }
    }

    private static List<string> CollectSubordinates(CrewMember member) //recursive method to collect all subordinates of a given crew member
    {
        var result = new List<string>();

        foreach (var subordinate in member.CrewSubordinates)
        {
            result.Add(subordinate.Name);                           // adding immidiate subordinate name to the resulting list
            result.AddRange(CollectSubordinates(subordinate));      // adding subordinate's subordinates recursively
        }

        return result;      // returning all collected subordinates
    }

    private static CrewMember? FindMember(CrewMember current, string name) //recursive method to find a crew member by name
    {
        if (current.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) //checking if the current member's name matches the target name
            return current;

        foreach (var subordinate in current.CrewSubordinates)   // iterating through all subordinates of the current member
        {
            var found = FindMember(subordinate, name); // recursively searching in the subordinates
            if (found != null)
                return found;
        }

        return null;
    }

    public static List<String> GetAllCrewSubordinates(CrewMember root, string targetName)// method to get all subordinates of a crew member by name
    {                                                                             // in case we want to use different hierarchy we can pass different root member
        var target = FindMember(root, targetName);  //finding the target crew member

        if (target == null)
        {
            Console.WriteLine($"Crew member '{targetName}' not found.");
            return new List<string>();
        }

        var result = CollectSubordinates(target);
        return result;
    }

    public static List<CrewMember> GetAtRiskCrewMembers(CrewMember root, string infected) // method to get all crew members at risk of infection
    {
        CrewMember infectedMember = FindMember(root, infected);

        if (infectedMember == null)
        {
            Console.WriteLine($"Crew member '{infected}' not found.");
            return new List<CrewMember>();
        }

        var atRisk = new List<CrewMember>();

        //add supervisor if present
        var current = infectedMember.Supervisor;

        while (current != null)     //go up the hierarchy to see the link leading up to root
        {
            atRisk.Add(current);
            current = current.Supervisor;
        }
        atRisk.Reverse(); // reverse to maintain hierarchy order

        //add all subordinates
        var subordinateNames = CollectSubordinates(infectedMember);

        foreach (var name in subordinateNames)  //loop through all subordinates of the infected member and find them in the hierarchy
        {
            var found = FindMember(root, name);
            if (found != null)
                atRisk.Add(found);
        }

        return atRisk;
    }

    private static void DisplayAllCrewMembers(CrewMember root)      //helper method to display all crew members in the hierarchy
    {
        var allNames = CrewMemberService.GetAllCrewSubordinates(root, root.Name);   // get all subordinates of the root member
        allNames.Insert(0, root.Name);                              // Include the root captain
        foreach (var name in allNames)                                  //output all names in the hierarchy
            Console.WriteLine($"- {name}");
    }
}