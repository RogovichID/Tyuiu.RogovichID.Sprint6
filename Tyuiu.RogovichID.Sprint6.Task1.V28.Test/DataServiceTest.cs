using Tyuiu.RogovichID.Sprint6.Task1.V28.Lib;

namespace Tyuiu.RogovichID.Sprint6.Task1.V28.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private readonly DataService ds = new DataService();

        [TestMethod]
        public void ValidGetMassFunction()
        {
            double[] result = ds.GetMassFunction(-5, 5);

            Assert.AreEqual(11, result.Length);
        }
    }
}


