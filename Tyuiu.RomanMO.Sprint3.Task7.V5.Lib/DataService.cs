using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.RomanMO.Sprint3.Task7.V5.Lib
{
    public class DataService : ISprint3Task7V5
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] res = new double[stopValue - startValue + 1];
            for (int i = 0; i < res.Length; i++)
            {
                int x = startValue + i;
                double denominator = 3 * x + 1.2;
                res[i] = denominator == 0 ? 0
                    : Math.Round(2 * Math.Sin(x) / denominator + Math.Cos(x) - 7 * x * 2, 2);
            }
            return res;
        }
    }
}
