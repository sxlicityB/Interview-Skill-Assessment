using SkillAssessment.Task_3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SkillAssessment.Task_3.Services;

namespace SkillAssessment.Task_3.HierarchyConfiguration;

public static class HierarchyFactory
{
    public static CrewMember DefineHierarchy()
    {
        //lowest hierarchy level crew members
        var alexanderRozhenko = new CrewMember { Name = "Alexander Rozhenko" };
        var julianBashir = new CrewMember { Name = "Julian Bashir" };

        // second level crew members
        var tashaYar = new CrewMember { Name = "Tasha Yar" };
        var KEhleyr = new CrewMember { Name = "K'Ehleyr", CrewSubordinates = { alexanderRozhenko } };
        var wesleyCrusher = new CrewMember { Name = "Wesley Crusher" };
        var alyssaOgawa = new CrewMember { Name = "Alyssa Ogawa", CrewSubordinates = { julianBashir } };

        // third level crew members
        var worf = new CrewMember { Name = "Worf son of Mog", CrewSubordinates = { KEhleyr, tashaYar } };
        var guinan = new CrewMember { Name = "Guinan" };
        var beverlyCrusher = new CrewMember { Name = "Beverly Crusher", CrewSubordinates = { wesleyCrusher, alyssaOgawa } };
        var lwaxanaTroi = new CrewMember { Name = "Lwaxana Troi" };
        var reginaldBarkley = new CrewMember { Name = "Reginald Barkley" };
        var mrData = new CrewMember { Name = "Mr. Data" };
        var milesOBrien = new CrewMember { Name = "Miles O'Brien" };

        //fourth level crew members
        var williamRiker = new CrewMember { Name = "William Riker", CrewSubordinates = { worf, guinan, beverlyCrusher } };
        var deanaTroi = new CrewMember { Name = "Deana Troi", CrewSubordinates = { lwaxanaTroi, reginaldBarkley } };
        var jordiLaForge = new CrewMember { Name = "Jordi La Forge", CrewSubordinates = { mrData, milesOBrien } };

        //captain (top of hierarchy)
        var jeanLucPicard = new CrewMember { Name = "Jean Luc Pickard", CrewSubordinates = { williamRiker, deanaTroi, jordiLaForge } };

        // assign supervisor relationships
        CrewMemberService.AssignSupervisors(jeanLucPicard);

        return jeanLucPicard;
    }
}