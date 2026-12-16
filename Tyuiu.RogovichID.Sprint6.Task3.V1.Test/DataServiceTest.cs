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
                { 19, 9, 18, -7, 24 },
                { 21, 16, 5, -7, -8 },
                { 25, 20, 28, 2, 6 },
                { 30, -13, 1, -15, 2 },
                { 31, 9, -3, -9, -18 }
            };

            int[,] actual = ds.Calculate(matrix);

            Assert.AreEqual(5, actual.GetLength(0));
            Assert.AreEqual(5, actual.GetLength(1));

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Assert.AreEqual(expected[i, j], actual[i, j]);
                }
            }
        }

        [TestMethod]
        public void ValidCalculateDoesNotChangeOriginal()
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

            int[,] result = ds.Calculate(matrix);

            Assert.AreEqual(25, matrix[0, 0]);
            Assert.AreEqual(19, result[0, 0]);
        }
    }
}
