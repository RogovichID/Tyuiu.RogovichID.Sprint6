using Tyuiu.RogovichID.Sprint6.Task3.V1.Lib;

namespace Tyuiu.RogovichID.Sprint6.Task3.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix =
            {
                { 25, 20, 28, 2, 6 },
                { 19, 9, 18, -7, 24 },
                { 21, 16, 5, -7, -8 },
                { 30, -13, 1, -15, 2 },
                { 31, 9, -3, -9, -18 }
            };

            int[,] expected =
            {
                { 19, 20, 28, 2, 6 },
                { 21, 9, 18, -7, 24 },
                { 25, 16, 5, -7, -8 },
                { 30, -13, 1, -15, 2 },
                { 31, 9, -3, -9, -18 }
            };

            int[,] actual = ds.Calculate(matrix);

            CollectionAssert.AreEqual(
                expected.Cast<int>().ToArray(),
                actual.Cast<int>().ToArray());
        }
    }
}
