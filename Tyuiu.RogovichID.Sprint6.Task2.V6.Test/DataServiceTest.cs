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
                59.486,
                38.466,
                -2.813,
                -19.669,
                -8.415,
                0.571,
                -6.297,
                -20.143,
                -3.511,
                38.128,
                59.601
            };

            Assert.AreEqual(expected.Length, result.Length);

            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], result[i], 0.001);
            }
        }

    }
}
