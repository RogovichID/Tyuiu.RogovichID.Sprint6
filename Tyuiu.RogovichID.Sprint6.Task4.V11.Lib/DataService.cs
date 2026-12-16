using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RogovichID.Sprint6.Task4.V11.Lib
{
    public class DataService : ISprint6Task4V11
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int length = stopValue - startValue + 1;
            double[] result = new double[length];

            for (int i = 0; i < length; i++)
            {
                double x = startValue + i;
                double denominator = 2 - 2 * x;

                double y;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Cos(x) + Math.Sin(x) / denominator - 4 * x;
                }

                result[i] = Math.Round(y, 2);
            }

            return result;
        }
    }
}

