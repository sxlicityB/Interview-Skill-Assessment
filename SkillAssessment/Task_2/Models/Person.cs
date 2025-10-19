using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillAssessment.Task_2.Models;

public class Person
{
    public string Name { get; set; }
    public string[] Starships { get; set; }
    public string Homeworld { get; set; }
    public string Url { get; set; } //url property to make it easier to compare with starship pilots urls
}