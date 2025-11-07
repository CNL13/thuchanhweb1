
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using thuchanhweb1.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace thuchanhweb1.Controllers
{
    [Route("Student")]
    [Route("Admin/Student")]
    public class StudentController : Controller
    {
        private static List<Student> _students = new List<Student>();

        static StudentController()
        {
            if (_students.Count == 0)
            {
                _students = new List<Student>
                {
                    new Student { Id = 101, Name = "Hải Nam", DateOfBirth = new DateTime(2001, 12, 1), Branch = Branch.IT, Gender = Gender.Male, IsRegular = true,  Address = "HN",  Email = "hainam@gmail.com" },
                    new Student { Id = 102, Name = "Minh Thư", DateOfBirth = new DateTime(2002, 1, 10), Branch = Branch.BE, Gender = Gender.Female, IsRegular = true,  Address = "QN",  Email = "minhthu@gmail.com" },
                    new Student { Id = 103, Name = "Văn Phúc", DateOfBirth = new DateTime(2001, 4, 21), Branch = Branch.CE, Gender = Gender.Male, IsRegular = false, Address = "ND",  Email = "phucvo@gmail.com" },
                    new Student { Id = 104, Name = "Xuân Mai", DateOfBirth = new DateTime(2001, 9, 1),  Branch = Branch.EE, Gender = Gender.Female, IsRegular = true,  Address = "NA",  Email = "maixuan@gmail.com" }
                };
            }
        }

        // Helpers
        private static List<SelectListItem> GetBranchSelectList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "IT", Value = ((int)Branch.IT).ToString() },
                new SelectListItem { Text = "BE", Value = ((int)Branch.BE).ToString() },
                new SelectListItem { Text = "CE", Value = ((int)Branch.CE).ToString() },
                new SelectListItem { Text = "EE", Value = ((int)Branch.EE).ToString() }
            };
        }

        private static IEnumerable<Gender> GetGenders() => Enum.GetValues(typeof(Gender)).Cast<Gender>();

        [HttpGet("")]
        [HttpGet("Index")]
        [HttpGet("/Admin/Student/List")]
        public IActionResult Index()
        {
            return View(_students);
        }

        [HttpGet("Create")]
        [HttpGet("/Admin/Student/Add")]
        public IActionResult Create()
        {
            ViewBag.AllBranches = GetBranchSelectList();
            ViewBag.AllGenders = GetGenders();
            return View(new Student { DateOfBirth = DateTime.Today });
        }

        [HttpPost("Create")]
        [HttpPost("/Admin/Student/Add")]
        public IActionResult Create(Student s)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AllBranches = GetBranchSelectList();
                ViewBag.AllGenders = GetGenders();
                return View(s);
            }

            s.Id = (_students.LastOrDefault()?.Id ?? 100) + 1;
            _students.Add(s);
            return View("Index", _students);
        }
    }
}
