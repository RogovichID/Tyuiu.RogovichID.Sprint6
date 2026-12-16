using Tyuiu.RogovichID.Sprint6.Task4.V11.Lib;

namespace Tyuiu.RogovichID.Sprint6.Task4.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            double[] result = ds.GetMassFunction(-5, 5);

            Assert.AreEqual(11, result.Length);

            Assert.AreEqual(-19.96, result[0]);
            Assert.AreEqual(0, result[6]);
            Assert.AreEqual(-19.16, result[10]);
        }

        [TestMethod]
        public void ValidGetMassFunctionSingleValue()
        {
            DataService ds = new DataService();

            double[] result = ds.GetMassFunction(1, 1);

            Assert.AreEqual(1, result.Length);
            Assert.AreEqual(0, result[0]);
        }
    }
}
