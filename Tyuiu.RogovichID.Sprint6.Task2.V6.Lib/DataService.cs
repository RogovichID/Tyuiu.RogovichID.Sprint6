using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RogovichID.Sprint6.Task2.V6.Lib
{
    public class DataService : ISprint6Task2V6
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int length = stopValue - startValue + 1;
            double[] result = new double[length];

            for (int i = 0; i < length; i++)
            {
                double x = startValue + i;
                double denominator = x - 0.7;

                if (Math.Abs(denominator) < 0.000001)
                {
                    result[i] = 0;
                }
                else
                {
                    double y = Math.Cos(x) / denominator
                               - Math.Sin(x) * 12 * x + 2;

                    result[i] = Math.Round(y, 2);
                }
            }

            return result;
        }
    }
}

