
using Tyuiu.RogovichID.Sprint6.Task7.V17.Lib;

namespace Tyuiu.RogovichID.Sprint6.Task7.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();

            string path = Path.Combine(
                Path.GetTempPath(),
                "test_matrix.csv"
            );

            File.WriteAllText(path, "1,2,3\n4,5,6\n7,8,9");

            int[,] expected =
            {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };

            int[,] actual = ds.GetMatrix(path);

            CollectionAssert.AreEqual(
                expected.Cast<int>().ToArray(),
                actual.Cast<int>().ToArray()
            );

            File.Delete(path);
        }
    }
}
