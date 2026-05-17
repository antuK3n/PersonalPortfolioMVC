using Microsoft.AspNetCore.Mvc;
using PersonalPortfolio.Models;
using System.Diagnostics;

namespace PersonalPortfolio.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Projects()
        {
            var projects = GetSampleProjects();
            return View(projects);
        }

        public IActionResult Skills()
        {
            var skills = GetSampleSkills();
            return View(skills);
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactMessage model)
        {
            if (ModelState.IsValid)
            {
                TempData["SuccessMessage"] = "Thank you for your message! I will get back to you soon.";
                return RedirectToAction("Contact");
            }
            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private List<Project> GetSampleProjects()
        {
            return new List<Project>
            {
                new Project
                {
                    Id = 1,
                    Title = "E-Commerce Platform",
                    Description = "A full-stack e-commerce solution with shopping cart, payment integration, and admin dashboard.",
                    Technology = "ASP.NET Core, SQL Server, Bootstrap",
                    ImageUrl = "/images/project1.jpg",
                    ProjectUrl = "#"
                },
                new Project
                {
                    Id = 2,
                    Title = "Task Management App",
                    Description = "A productivity application for managing tasks, deadlines, and team collaboration.",
                    Technology = "C#, Entity Framework, React",
                    ImageUrl = "/images/project2.jpg",
                    ProjectUrl = "#"
                },
                new Project
                {
                    Id = 3,
                    Title = "Weather Dashboard",
                    Description = "Real-time weather monitoring dashboard with historical data visualization.",
                    Technology = "ASP.NET MVC, Chart.js, REST API",
                    ImageUrl = "/images/project3.jpg",
                    ProjectUrl = "#"
                }
            };
        }

        private List<Skill> GetSampleSkills()
        {
            return new List<Skill>
            {
                new Skill { Id = 1, Name = "C#", Proficiency = 90, Category = "Programming" },
                new Skill { Id = 2, Name = "ASP.NET Core", Proficiency = 85, Category = "Framework" },
                new Skill { Id = 3, Name = "SQL Server", Proficiency = 80, Category = "Database" },
                new Skill { Id = 4, Name = "HTML/CSS", Proficiency = 85, Category = "Frontend" },
                new Skill { Id = 5, Name = "JavaScript", Proficiency = 75, Category = "Programming" },
                new Skill { Id = 6, Name = "Entity Framework", Proficiency = 80, Category = "ORM" }
            };
        }
    }
}
