using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace SkillAssessment.Task_3.Models;

public class CrewMember
{
    public string Name { get; set; }
    public List<CrewMember> CrewSubordinates { get; set; } = new List<CrewMember>(); // initializing to avoid null reference exception in HierarchyFActory
    public CrewMember? Supervisor { get; set; }
}