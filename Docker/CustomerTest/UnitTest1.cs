using ConAppCustomer;

namespace CustomerTest
{
    public class Tests
    {
        ICustomerService obj1;
        List<Customer> cList;
        [SetUp]
        public void Setup()
        {
            cList = new List<Customer>();
            obj1 = new CustomerService();
        }

        [Test]
        public void GetAllTest()
        {
            cList = obj1.GetAll();
            Assert.AreEqual(cList, obj1.GetAll());
            
        }
        [Test]
        public void TestAllProperties()
        {
            cList = obj1.GetAll();
            foreach(Customer customer in cList)
            {
                Assert.IsNotNull(customer.Id);
                Assert.IsNotNull(customer.Name);
                Assert.IsNotNull(customer.ODLimit);
                Assert.IsNotNull(customer.MSDate);
            }
        }
        [Test]
        public void CustomersUniqueTest()
        {
            List<Customer> customers = obj1.GetAll();
            Assert.That(customers, Is.Unique);
        }
        [Test]
        public void NulValuesTest()
        {
            Assert.Pass();
        }
    }
}