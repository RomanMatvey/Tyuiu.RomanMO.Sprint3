using Tyuiu.RomanMO.Sprint3.Task1.V22.Lib;
namespace Tyuiu.RomanMO.Sprint3.Task1.V22.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        DataService ds = new DataService();
        [TestMethod]
        public void CheckSigmaExample()
        {
            int startValue = 1;
            int endValue = 20;
            double Value = 1;
            double res = ds.GetSumSeries(Value, startValue, endValue);
            double res_wait = 0.809;
            Assert.AreEqual(res, res_wait);
        }
    }
}
