using Tyuiu.RogovichID.Sprint6.Task0.V25.Lib;
namespace Tyuiu.RogovichID.Sprint6.Task0.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            double result = ds.Calculate(3);

            Assert.AreEqual(0.8660254037844387, result, 0.000001);
        }
    }
}
