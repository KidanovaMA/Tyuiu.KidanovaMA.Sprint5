using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.KidanovaMA.Sprint5.Task4.V23.Lib
{
    public class DataService : ISprint5Task4V23
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path).Trim();
            double x = double.Parse(strX.Replace(',', '.'), CultureInfo.InvariantCulture);

            double res = 1.0 / Math.Pow(x, 3) + 2 + Math.Cos(x);
            res = Math.Round(res, 3);

            return res;
        }
    }
}
