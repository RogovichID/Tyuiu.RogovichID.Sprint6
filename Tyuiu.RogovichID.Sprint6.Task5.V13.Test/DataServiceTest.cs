using Tyuiu.RogovichID.Sprint6.Task5.V13.Lib;

namespace Tyuiu.RogovichID.Sprint6.Task5.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(
                    path,
                    "5.12356\n12.45678\n-3.98765\n9.9999");

                double[] expected =
                {
                    5.124,
                    12.457,
                    -3.988,
                    10.000
                };

                double[] actual = ds.LoadFromDataFile(path);

                CollectionAssert.AreEqual(expected, actual);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void ValidLoadFromDataFileEmpty()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path, "");

                double[] actual = ds.LoadFromDataFile(path);

                Assert.AreEqual(0, actual.Length);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
