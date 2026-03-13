using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppLinqEx2
{
    public class EmpHandler : IEmpHandler
    {
        private List<Emp> emps = new List<Emp>()
        {
            new Emp(){Id=1,Name="jay",Salary=98500.33,DOJ=new DateTime(day:07,month:10,year:2024),Designation="Manager"},
            new Emp(){Id=2,Name="yash",Salary=99666.33,DOJ=new DateTime(day:26,month:2,year:2025),Designation="HR"},
            new Emp(){Id=3,Name="harinivas",Salary=88500.33,DOJ=new DateTime(day:11,month:10,year:2023),Designation="Tester"},
            new Emp(){Id=4,Name="ganesh",Salary=98500.33,DOJ=new DateTime(day:12,month:12,year:2020),Designation="Developer"},
            new Emp(){Id=5,Name="yadavalli rajyalaxmi",Salary=996634.33,DOJ=new DateTime(day:26,month:2,year:2025),Designation="Manager"},
            new Emp(){Id=6,Name="harinivas",Salary=88500.33,DOJ=new DateTime(day:11,month:10,year:2023),Designation="Tester"},
            new Emp(){Id=10,Name="ganesh",Salary=98500.33,DOJ=new DateTime(day:12,month:12,year:2020),Designation="Developer"},
        };
        public void CreateEmp(Emp emp)
        {
            emps.Add(emp);
        }

        public void DeleteEmp(int id)
        {
            Emp emp = emps.SingleOrDefault(e => e.Id == id);
            if(emp != null)
            {
                emps.Remove(emp);
            }
            else
            {
                Console.WriteLine($"No such Employee Id {emp.Id} exist.");
            }
        }

        public IEnumerable<Emp> GetAllEmps()
        {
            return emps;
        }

        public Emp GetEmpById(int id)
        {
            Emp emp = emps.FirstOrDefault(e => e.Id == id);
            return emp;
        }

        public Emp GetEmpByName(string name)
        {
            Emp emp = emps.FirstOrDefault(e => e.Name == name);
            return emp;
        }

        public void UpdateEmp(Emp emp)
        {
            var exEmp = GetEmpById(emp.Id);
            if(exEmp != null)
            {
                exEmp.Name = emp.Name;
                exEmp.Designation = emp.Designation;
                exEmp.Salary = emp.Salary;
                exEmp.DOJ = emp.DOJ;
                Console.WriteLine("Employee Updated Successfully.");
            }
            else
            {
                Console.WriteLine($"No such Employee Id {emp.Id} exists.");
            }
        }
    }
}
