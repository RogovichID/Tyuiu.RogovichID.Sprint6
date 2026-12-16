using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RogovichID.Sprint6.Task1.V28.Lib
{
    public class DataService : ISprint6Task1V28
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int length = stopValue - startValue + 1;
            double[] result = new double[length];

            for (int i = 0; i < length; i++)
            {
                int x = startValue + i;

                double denominator = 2.0;
                double value = 0;

                if (denominator != 0)
                {
                    value = Math.Cos(x) + (4.0 * x) / denominator
                            - Math.Sin(x) * 3 * x;
                }

                result[i] = Math.Round(value, 2);
            }

            return result;
        }
    }
}

