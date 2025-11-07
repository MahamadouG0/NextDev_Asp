using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NextDev_Asp.Models;

namespace NextDev_Asp.Controllers;

public class TeamController : Controller
{
    public IEnumerable<TeamMember> TeamMembers { get; set; }

    public TeamController()
    {
        TeamMembers = new List<TeamMember>
            {
                new TeamMember
                {
                    MemberID = 1,
                    MemberFullName = "JEFFREY BROWN",
                    MemberTitle = "Creative Leader",
                    MemberDescription = "Adipiscing elit, sed do eiusmod tempor incididunt ut labore",
                    MemberPhone = "+227 00 00 00 00",
                    MemberEmail = "info@jeffreybrown.com",
                    MemberAddress = "Boukoki - Niamey, Niger",
                    MemberImage = "/images/img_1.png"
                },
                new TeamMember
                {
                    MemberID = 2,
                    MemberFullName = "ALEX GREENFIELD",
                    MemberTitle = "Senior Developer",
                    MemberDescription = "Adipiscing elit, sed do eiusmod tempor incididunt ut labore",
                    MemberPhone = "555-5678",
                    MemberEmail = "info@alexgreenfield.com",
                    MemberAddress = "Soni - Niamey, Niger",
                    MemberImage = "/images/img_2.png"
                },
                new TeamMember
                {
                    MemberID = 3,
                    MemberFullName = "LINDA LARSON",
                    MemberTitle = "UX Designer",
                    MemberDescription = "Adipiscing elit, sed do eiusmod tempor incididunt ut labore",
                    MemberPhone = "555-8765",
                    MemberEmail = "info@lindalarson.com",
                    MemberAddress = "Kalley-Est - Niamey, Niger",
                    MemberImage = "/images/img_3.png"

                },
                new TeamMember
                {
                    MemberID = 4,
                    MemberFullName = "ANN RICHMOND",
                    MemberTitle = "QA Engineer",
                    MemberDescription = "Adipiscing elit, sed do eiusmod tempor incididunt ut labore",
                    MemberPhone = "555-4321",
                    MemberEmail = "inf@annrichmond",
                    MemberAddress = "Lazaré - Niamey, Niger",
                    MemberImage = "/images/img_4.png"
                }
            };
    }

    public IActionResult Index()
    {
        return View(TeamMembers);
    }

    public IActionResult Detail()
    {
        return View();
    }
    public IActionResult Detail1()
    {
        return View();
    }
    public IActionResult Detail2()
    {
        return View();
    }
    public IActionResult Detail3()
    {
        return View();
    }
    public IActionResult Detail4()
    {
        return View();
    }
    public IActionResult Detail5()
    {
        return View();
    }

}
