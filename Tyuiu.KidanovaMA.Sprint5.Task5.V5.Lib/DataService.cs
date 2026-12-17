using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.KidanovaMA.Sprint5.Task5.V5.Lib
{
    public class DataService : ISprint5Task5V5
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] parts = text.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            double min = double.MaxValue;
            double max = double.MinValue;

            foreach (string part in parts)
            {
                double value = double.Parse(part.Replace(',', '.'), CultureInfo.InvariantCulture);
                if (value % 1 == 0)
                {
                    if (value < min) min = value;
                    if (value > max) max = value;
                }
            }

            double res = Math.Round(max - min, 3);
            return res;
        }
    }
}
