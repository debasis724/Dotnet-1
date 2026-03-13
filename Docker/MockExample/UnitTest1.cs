using EmpManagement;
using Moq;

namespace MockExample
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void MockTestExample()
        {
            //CheckEmp chk = new CheckEmp();
            //ProcessEmp process = new ProcessEmp();
            //Assert.AreEqual(true, process.insertEmp(chk));
            Mock<CheckEmp> chk = new Mock<CheckEmp>();
            chk.Setup(x => x.checkEmpExist()).Returns(true);
            ProcessEmp process = new ProcessEmp();
            Assert.AreEqual(true, process.insertEmp(chk.Object));
        }

        [Test]
        public void Test1()
        {
            Assert.Pass();
        }
    }
}