using Tyuiu.RomanMO.Sprint3.Task2.V15.Lib;
namespace Tyuiu.RomanMO.Sprint3.Task2.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        DataService ds = new DataService();
        [TestMethod]
        public void CheckSigmaExample()
        {
            double res = ds.GetSumSeries(0.5, 1, 20);
            Assert.AreEqual(0.298, res);
        }
    }
}
