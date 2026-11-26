using Tyuiu.RomanMO.Sprint3.Task6.V24.Lib;
namespace Tyuiu.RomanMO.Sprint3.Task6.V24.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        DataService ds = new DataService();
        [TestMethod]
        public void CountDivisors()
        {
            int res = ds.GetSumTheDivisors(17, 26);
            Assert.AreEqual(41, res);
        }
    }
}
