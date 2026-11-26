using Tyuiu.RomanMO.Sprint3.Task3.V13.Lib;
namespace Tyuiu.RomanMO.Sprint3.Task3.V13.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        DataService ds = new DataService();
        [TestMethod]
        public void CheckNumber()
        {
            int res = ds.ConvertStringToInt("?sd!! 5gh. s!");
            Assert.AreEqual(5, res);
        }
    }
}
