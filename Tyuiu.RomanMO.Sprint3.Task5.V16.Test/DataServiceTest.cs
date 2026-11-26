using Tyuiu.RomanMO.Sprint3.Task5.V16.Lib;
namespace Tyuiu.RomanMO.Sprint3.Task5.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        DataService ds = new DataService();
        [TestMethod]
        public void CheckSigmaFunc()
        {
            double res = ds.GetSumSumSeries(2, 1, 1, 3, 10);
            Assert.AreEqual(-0.252, res);
        }
    }
}
