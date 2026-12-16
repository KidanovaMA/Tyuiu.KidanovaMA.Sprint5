using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;

namespace Tyuiu.KidanovaMA.Sprint5.Task1.V27.Lib
{
    public class DataService : ISprint5Task1V27
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            if (fileExists)
            {
                File.Delete(path);
            }

            double y;
            string strY;
            for (int x = startValue; x <= stopValue; x++)
            {
                double denom = Math.Sin(x) - 3 + x;
                if (denom == 0)
                {
                    y = 0;
                }
                else
                {
                    y = (3 * x - 1.5) / denom + 2;
                    y = Math.Round(y, 2);
                }

                strY = Convert.ToString(y);

                if (x != stopValue)
                {
                    File.AppendAllText(path, strY + Environment.NewLine);
                }
                else
                {
                    File.AppendAllText(path, strY);
                }
            }

            return path;
        }
    }
}
