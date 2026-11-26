using Tyuiu.RomanMO.Sprint3.Task7.V5.Lib;
namespace Tyuiu.RomanMO.Sprint3.Task7.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        DataService ds = new DataService();
        [TestMethod]
        public void FuncTest()
        {
            double[] res = ds.GetMassFunction(-1, 1);
            double[] wait_res = { 15.48, 1.0, -13.06 };
            CollectionAssert.AreEqual(wait_res, res);
        }
    }
}
