using System.Text;
using System.Threading.Tasks;

using Tyuiu.KidanovaMA.Sprint5.Task7.V3.Lib;

namespace Tyuiu.KidanovaMA.Sprint5.Task7.V3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #3                                                              *");
            Console.WriteLine("* Выполнила: Киданова Мария Александровна | АСОиУБ 26-1                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(" УСЛОВИЕ:                                                                 *");
            Console.WriteLine("* Дан файл С:\\DataSprint5\\InPutDataFileTask7V3.txt в котором есть       *");
            Console.WriteLine("* набор символьных данных.Удалить все русские буквы из файла. Полученный  *");
            Console.WriteLine("* результат сохранить в файл OutPutDataFileTask7V3.txt.                   *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine("C:\\", "DataSprint5", "InPutDataFileTask7V3.txt");
            Console.WriteLine("Данные находятся в файле: " + path);


            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string pathSaveFile = ds.LoadDataAndSave(path);
            Console.WriteLine("Файл: " + pathSaveFile);
            Console.WriteLine("Создан!");


            Console.ReadKey();
        }
    }
}