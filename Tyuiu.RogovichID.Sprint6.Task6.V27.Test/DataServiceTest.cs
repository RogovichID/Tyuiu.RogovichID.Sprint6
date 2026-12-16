
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RogovichID.Sprint6.Task6.V27.Lib;
using System.IO;

namespace Tyuiu.RogovichID.Sprint6.Task6.V27.Test
{
    [TestClass]
    public class DataServiceTest
    {
        
        [TestMethod]
        public void ValidCollectTextFromFileEmpty()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path, "Hah ha ps ff");

                string result = ds.CollectTextFromFile(path);

                Assert.AreEqual("Hah ha", result);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
