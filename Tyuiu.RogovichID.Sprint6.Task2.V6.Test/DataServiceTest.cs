using Tyuiu.RogovichID.Sprint6.Task2.V6.Lib;

namespace Tyuiu.RogovichID.Sprint6.Task2.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            double[] result = ds.GetMassFunction(-5, 5);

            double[] expected =
            {
                59.48,
                38.46,
                -2.81,
                -19.66,
                -8.41,
                0.57,
                -6.29,
                -20.14,
                -3.51,
                38.12,
                59.60
            };

            Assert.AreEqual(expected.Length, result.Length);

            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], result[i]);
            }
        }

    }
}
