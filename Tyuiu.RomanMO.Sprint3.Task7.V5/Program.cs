using Tyuiu.RomanMO.Sprint3.Task7.V5.Lib;

namespace Tyuiu.RomanMO.Sprint3.Task7.V5
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #3 | Выполнил: Роман М. О. | ПКТб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #5                                                              *");
            Console.WriteLine("* Выполнил: Роман Матвей Олегович | ПКТб-26-1                             *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Табулировать F(x) = 2sin(x)/(3x + 1,2) + cos(x) - 7x*2.                 *");
            Console.WriteLine("* Диапазон [-5, 5], шаг 1. При делении на ноль вернуть 0.                 *");
            Console.WriteLine("* Записать значения в массив, округляя до двух знаков.                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int StartVal = -5;
            int StopVal = 5;
            Console.WriteLine($"Начало отрезка = {StartVal}");
            Console.WriteLine($"Конец отрезка = {StopVal}");
            double[] res = ds.GetMassFunction(StartVal, StopVal);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("X\tF(x)");
            for (int i = 0; i < res.Length; i++)
            {
                Console.WriteLine($"{StartVal + i}\t{res[i]}");
            }

        }
    }
}
