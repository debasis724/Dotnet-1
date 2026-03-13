namespace NUnitExampleOne
{
    [TestFixture]
    public class Tests
    {
        NUnitExampleOne.Math obj;
        [SetUp]
        public void Setup()
        {
            
        }

        [Test]
        public void TestAreEqual()
        {
            int num1 = 2;
            int num2 = 2;
            Assert.AreEqual(num1,num2);
        }
        [Test]
        public void isEmpty()
        {
            string name = string.Empty;
            Assert.IsEmpty(name);
        }
        [Test]
        public void isNull()
        {
            string name = null;
            Assert.IsNull(name);
        }
        [Test]
        public void collectionTest()
        {
            List<string> colors = new List<string> { "Red", "Green", "Blue", "Pink" };
            Assert.Contains("Green", colors);
        }
        [Test]
        public void collectionSubSetTest()
        {
            List<string> colors = new List<string> { "Red", "Green", "Blue", "Pink" };
            List<string> favColors = new List<string> { "pink" };
            
        }
        [Test]
        public void IsUniqueTest()
        {
            List<string> colors = new List<string> { "Red", "Green", "Blue", "Pink" };
            Assert.That(colors, Is.Unique);

        }

        public void MultiTest()
        {
            int num1, num2, res;
            num1 = 5;num2 = 10;
            res = 50;
            Assert.AreEqual(res, obj.Mul(num1, num2));
        }
    }
}