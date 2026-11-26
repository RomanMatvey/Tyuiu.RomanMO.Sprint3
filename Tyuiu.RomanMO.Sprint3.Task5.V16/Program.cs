using Tyuiu.RomanMO.Sprint3.Task5.V16.Lib;

namespace Tyuiu.RomanMO.Sprint3.Task5.V16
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
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #16                                                             *");
            Console.WriteLine("* Выполнил: Роман Матвей Олегович | ПКТб-26-1                             *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Вычислить двойную сумму cos(k) по i от 1 до 3 и k от 1 до 10.           *");
            Console.WriteLine("* К полученной сумме прибавить x^2, где x = 2.                            *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int x = 2;
            int StartValue1 = 1, StopValue1 = 3;
            int StartValue2 = 1, StopValue2 = 10;
            Console.WriteLine($"Значение x = {x}");
            Console.WriteLine($"Первый ряд от {StartValue1} до {StopValue1}");
            Console.WriteLine($"Второй ряд от {StartValue2} до {StopValue2}");
            double res = ds.GetSumSumSeries(x, StartValue1, StartValue2, StopValue1, StopValue2);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine($"Значение функции = {res}");

        }
    }
}
