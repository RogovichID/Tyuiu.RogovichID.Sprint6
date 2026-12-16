using tyuiu.cources.programming.interfaces.Sprint6;

using System.Globalization;

namespace Tyuiu.RogovichID.Sprint6.Task5.V13.Lib
{
    public class DataService : ISprint6Task5V13
    {
        public double[] LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);

            string[] parts = text.Split(
                new char[] { ' ', '\n', '\r', '\t', ';' },
                StringSplitOptions.RemoveEmptyEntries);

            List<double> result = new List<double>();

            foreach (string part in parts)
            {
                string numberText = part.Replace(',', '.');

                if (double.TryParse(numberText,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double number))
                {
                    if (number < 10)
                    {
                        result.Add(Math.Round(number, 3));
                    }
                }
            }

            return result.ToArray();
        }
    }
}
