using System.IO;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.KidanovaMA.Sprint5.Task7.V3.Lib
{
    public class DataService : ISprint5Task7V3
    {
        public string LoadDataAndSave(string path)
        {
            string pathSaveFile = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V3.txt");

            if (File.Exists(pathSaveFile))
            {
                File.Delete(pathSaveFile);
            }

            string content = File.ReadAllText(path);
            StringBuilder sb = new StringBuilder();

            foreach (char c in content)
            {
                bool isRussian = (c >= 'А' && c <= 'Я') ||
                                 (c >= 'а' && c <= 'я') ||
                                 c == 'Ё' || c == 'ё';

                if (!isRussian)
                {
                    sb.Append(c);
                }
            }

            File.WriteAllText(pathSaveFile, sb.ToString());
            return pathSaveFile;
        }
    }
}
