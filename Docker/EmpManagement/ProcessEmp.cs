using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmpManagement
{
    public class ProcessEmp
    {
        public bool insertEmp(CheckEmp objCheck)
        {
            objCheck.checkEmpExist();
            return true;
        }
    }
}
