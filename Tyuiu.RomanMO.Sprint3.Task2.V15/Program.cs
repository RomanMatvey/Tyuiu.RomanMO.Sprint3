using Tyuiu.RomanMO.Sprint3.Task2.V15.Lib;

namespace Tyuiu.RomanMO.Sprint3.Task2.V15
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
            Console.WriteLine("* Задание #2                                                              *");
            Console.WriteLine("* Вариант #15                                                             *");
            Console.WriteLine("* Выполнил: Роман Матвей Олегович | ПКТб-26-1                             *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Вычислить сумму (a^k + 1/2) * cos(k) для k от 1 до 20.                  *");
            Console.WriteLine("* Использовать цикл do...while, a = 0,5.                                  *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            double a = 0.5;
            int StartValue = 1;
            int StopValue = 20;
            Console.WriteLine($"Значение a = {a}");
            Console.WriteLine($"Стартовое значение = {StartValue}");
            Console.WriteLine($"Конечное значение = {StopValue}");
            double res = ds.GetSumSeries(a, StartValue, StopValue);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine($"Сумма ряда = {res}");

        }
    }
}
