using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.KidanovaMA.Sprint5.Task6.V30.Lib
{
    public class DataService : ISprint5Task6V30
    {
        public int LoadFromDataFile(string path)
        {
            int count = 0;
            string text = File.ReadAllText(path);
            string[] words = text.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string word in words)
            {
                if (word.Length == 8)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
