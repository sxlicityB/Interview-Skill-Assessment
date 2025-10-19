using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillAssessment.Task_2.Models;

public class SwapiResponse<T>       // To convert response to a generic
{
    public string Next { get; set; }
    public List<T> Results { get; set; }
}