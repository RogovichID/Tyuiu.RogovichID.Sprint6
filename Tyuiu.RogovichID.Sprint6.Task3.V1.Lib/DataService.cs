using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RogovichID.Sprint6.Task3.V1.Lib
{
    public class DataService : ISprint6Task3V1
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            int[,] result = (int[,])matrix.Clone();

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - i - 1; j++)
                {
                    if (result[j, 0] > result[j + 1, 0])
                    {
                        for (int k = 0; k < columns; k++)
                        {
                            int temp = result[j, k];
                            result[j, k] = result[j + 1, k];
                            result[j + 1, k] = temp;
                        }
                    }
                }
            }

            return result;
        }
    }
}

