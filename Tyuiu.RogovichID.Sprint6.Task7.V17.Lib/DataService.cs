using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RogovichID.Sprint6.Task7.V17.Lib
{
    public class DataService : ISprint6Task7V17
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);

            int rows = lines.Length;

            string[] firstRow = lines[0]
                .Replace(';', ' ')
                .Replace(',', ' ')
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            int columns = firstRow.Length;

            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                string[] numbers = lines[i]
                    .Replace(';', ' ')
                    .Replace(',', ' ')
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = int.Parse(numbers[j]);
                }
            }

            // Изменяем четные числа во второй строке
            for (int j = 0; j < columns; j++)
            {
                if (matrix[1, j] % 2 == 0)
                {
                    matrix[1, j] = 4;
                }
            }

            return matrix;
        }
    }
}
