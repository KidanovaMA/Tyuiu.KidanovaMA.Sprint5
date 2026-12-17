using Tyuiu.KidanovaMA.Sprint5.Task7.V3.Lib;
using System.IO;

namespace Tyuiu.KidanovaMA.Sprint5.Task7.V3.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadDataAndSave()
        {
            DataService ds = new DataService();
            string path = Path.Combine("C:\\", "DataSprint5", "InPutDataFileTask7V3.txt");

            string res = ds.LoadDataAndSave(path);

            FileInfo fileInfo = new FileInfo(res);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }
    }
}
