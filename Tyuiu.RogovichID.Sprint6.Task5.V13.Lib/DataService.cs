using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RogovichID.Sprint6.Task5.V13.Lib
{
    public class DataService : ISprint6Task5V13
    {
        public double[] LoadFromDataFile(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Файл не найден!", path);
            }

            string text = File.ReadAllText(path);

            var matches = System.Text.RegularExpressions.Regex.Matches(
                text,
                @"[-+]?(?:\d+(?:[.,]\d*)?|[.,]\d+)(?:[eE][-+]?\d+)?");

            double[] result = new double[matches.Count];

            for (int i = 0; i < matches.Count; i++)
            {
                string number = matches[i].Value.Replace(',', '.');

                double value = double.Parse(
                    number,
                    System.Globalization.CultureInfo.InvariantCulture);

                result[i] = Math.Round(value, 3);
            }

            return result;
        }
    }
}
