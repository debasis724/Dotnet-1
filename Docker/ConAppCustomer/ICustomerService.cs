using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppCustomer
{
    public interface ICustomerService
    {
        List<Customer> GetAll();
        Customer GetByCustomerId(int id);


    }
}
