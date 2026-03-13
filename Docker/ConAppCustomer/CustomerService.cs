using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppCustomer
{
    public class CustomerService : ICustomerService
    {
        public static List<Customer> lst = new List<Customer>()
        {
            new Customer() {Id = 1, Name = "Vicky", MSDate = new DateTime(day:23, month:1, year:2023), ODLimit = 23000},
            new Customer() {Id = 2, Name = "Raja", MSDate = new DateTime(day:21, month:1, year:2022), ODLimit = 23030},
            new Customer() {Id = 3, Name = "Papun", MSDate = new DateTime(day:24, month:1, year:2026), ODLimit = 232320},
            new Customer() {Id = 4, Name = "Pintu", MSDate = new DateTime(day:11, month:1, year:2021), ODLimit = 2302350},
        };
        public List<Customer> GetAll()
        {
            return lst;
        }

        public Customer GetByCustomerId(int id)
        {
            var customer = lst.FirstOrDefault(x => x.Id == id);
            return customer;
        }
    }
}
