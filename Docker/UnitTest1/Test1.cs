using AuthLibrary;

namespace UnitTest1
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void NullTest()
        {
            string username = string.Empty;
            string password = string.Empty;
            string expResult = "Please provide username and password";
            Assert.AreEqual(expResult, Auth.SignIn(username, password));
        }
        [TestMethod]
        public void FailTest()
        {
            string username = "aa";
            string password = "bb";
            string expResult = "Authentication fialed";
            Assert.AreEqual(expResult, Auth.SignIn(username, password));
        }
        [TestMethod]
        public void SuccessTest()
        {
            string username = "vicky";
            string password = "vicky";
            string expResult = "SignIn Success";
            Assert.AreEqual(expResult, Auth.SignIn(username, password));
        }
    }
}
