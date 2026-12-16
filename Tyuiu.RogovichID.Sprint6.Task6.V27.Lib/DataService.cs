using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.RogovichID.Sprint6.Task6.V27.Lib
{
    public class DataService : ISprint6Task6V27
    {
        public string CollectTextFromFile(string path)
        {
            string text = File.ReadAllText(path);

            string[] words = text.Split(
                new char[] { ' ', '\n', '\r', '\t' },
                StringSplitOptions.RemoveEmptyEntries
            );

            List<string> result = new List<string>();

            foreach (string word in words)
            {
                if (word.Contains('H'))
                {
                    result.Add(word);
                }
            }

            return string.Join(" ", result);
        }

    }
}
