using Tyuiu.RomanMO.Sprint3.Task4.V18.Lib;
namespace Tyuiu.RomanMO.Sprint3.Task4.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        DataService ds = new DataService();
        [TestMethod]
        public void FuncExample()
        {
            double res = ds.Calculate(-5, 5);
            Assert.AreEqual(2.993, res);
        }
    }
}
