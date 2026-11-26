using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.RomanMO.Sprint3.Task3.V13.Lib
{
    public class DataService : ISprint3Task3V13
    {
        public int ConvertStringToInt(string value)
        {
            string res = "";
            foreach (char symbol in value)
            {
                if (symbol >= '0' && symbol <= '9') res += symbol;
            }
            return Convert.ToInt32(res);
        }
    }
}
