using FirstWebApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpsController : ControllerBase
    {
        private static List<Emp> listEmps = new List<Emp>
        {
            new Emp{Id = 1, Name = "Debasis Pradhan", Designation = "Manager", Salary = 1200000.50 },
            new Emp{Id = 2, Name = "Tanmaya Pradhan", Designation = "Team Lead", Salary = 600000.50 },
            new Emp{Id = 3, Name = "Ashutosh Pradhan", Designation = "Senior Software Engineer", Salary = 300000.50 },
            new Emp{Id = 4, Name = "Chinamya Pradhan", Designation = "Junior Software Engineer", Salary = 200000.50 },
            new Emp{Id = 5, Name = "Rahul Dev Pradhan", Designation = "Associate Software Engineer", Salary = 100000.50 },
        };

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(listEmps);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            Emp emp = listEmps.SingleOrDefault(x => x.Id == id);
            if(emp != null)
            {
                return Ok(emp);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        public IActionResult Create(Emp emp)
        {
            emp.Id = listEmps.Max(e => e.Id) + 1;
            listEmps.Add(emp);
            return CreatedAtAction("Get", new { id = emp.Id }, emp);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Emp emp)
        {
            if(id != emp.Id)
            {
                return BadRequest();
            }
            else
            {
                var existingEmp = listEmps.SingleOrDefault(x => x.Id == id);
                if(existingEmp != null)
                {
                    existingEmp.Name = emp.Name;
                    existingEmp.Designation = emp.Designation;
                    existingEmp.Salary = emp.Salary;
                    return NoContent();
                }
                else
                {
                    return NotFound();
                }
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var emp = listEmps.SingleOrDefault(x => x.Id == id);
            if (emp != null)
            {
                listEmps.Remove(emp);
                return Ok(emp);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
