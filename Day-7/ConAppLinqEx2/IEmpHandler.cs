using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppLinqEx2
{
    public interface IEmpHandler
    {
        IEnumerable<Emp> GetAllEmps();
        Emp GetEmpById(int id);
        Emp GetEmpByName(string name);
        void UpdateEmp(Emp emp);
        void DeleteEmp(int id);
        void CreateEmp(Emp emp);

    }
}
