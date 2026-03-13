using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using WebAppMvc.Models;

namespace WebAppMvc.Controllers
{
    public class EmpsController : Controller
    {
        private static List<Emp> listEmps = new List<Emp>()
        {
            new Emp{Id=1,Name="sam",Designation="Manager",Salary=98000},

            new Emp{Id=2,Name="ram",Designation="hr",Salary=92000},

            new Emp{Id=3,Name="harinivas",Designation="Employee",Salary=94000},
        };
        public IActionResult Index()
        {
            return View(listEmps);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Emp());
        }

        [HttpPost]
        public IActionResult Create(Emp model)
        {
            if(ModelState.IsValid)
            {
                listEmps.Add(model);
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Emp emp = listEmps.SingleOrDefault(x => x.Id == id);
            if (emp != null)
            {
                return View(emp);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        public IActionResult Edit(Emp model)
        {
            Emp emp = listEmps.SingleOrDefault(x => x.Id == model.Id);
            if (emp != null)
            {
                emp.Name = model.Name;
                emp.Salary = model.Salary;
                emp.Designation = model.Designation;
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            Emp emp = listEmps.SingleOrDefault(x => x.Id == id);
            if(emp != null)
            {
                return View(emp);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        public IActionResult Delete(Emp model)
        {
            Emp emp = listEmps.SingleOrDefault(x => x.Id == model.Id);
            if (emp != null)
            {
                listEmps.Remove(emp);
                return RedirectToAction("Index");
            }
            return View();
        }

        public IActionResult Details(int id)
        {
            Emp emp = listEmps.SingleOrDefault(x => x.Id == id);
            if(emp != null)
            {
                return View(emp);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
