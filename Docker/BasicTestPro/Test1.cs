using CalcApp;

namespace BasicTestPro
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void AddTest()
        {
            Calculation calculation = new Calculation();
            int fnum = 10;
            int snum = 5;
            int expRes = 15;
            Assert.AreEqual(expRes, calculation.Add(fnum, snum));
        }
        [TestMethod]
        public void DiffTest()
        {
            Calculation calculation = new Calculation();
            int fnum = 10;
            int snum = 5;
            int expRes = 5;
            Assert.AreEqual(expRes, calculation.Diff(fnum, snum));
        }
        [TestMethod]
        public void MulTest()
        {
            Calculation calculation = new Calculation();
            int fnum = 10;
            int snum = 5;
            int expRes = 50;
            Assert.AreEqual(expRes, calculation.Mul(fnum, snum));
        }
    }
}
