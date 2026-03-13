using Microsoft.AspNetCore.Mvc;
using WebAppEmps.Models;

namespace WebAppEmps.Controllers
{
    public class EmpsController : Controller
    {
        static List<Emp> listEmps = new List<Emp>()
        {
            new Emp {Id = 1, Name = "Vicky", Designation = "Software Engineer", Salary = 100.00},
            new Emp {Id = 2, Name = "Raja", Designation = "Senior Software Engineer", Salary = 1000.00},
            new Emp {Id = 3, Name = "Pintu", Designation = "Junior Software Engineer", Salary = 10.00},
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
            if (ModelState.IsValid)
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
            if (emp != null)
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
