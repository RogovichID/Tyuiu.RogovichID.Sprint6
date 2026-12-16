
using Tyuiu.RogovichID.Sprint6.Task5.V13.Lib;

namespace Tyuiu.RogovichID.Sprint6.Task5.V13
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonExecute_RID_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"C:\DataSprint6\InPutDataFileTask5V13.txt";

                DataService ds = new DataService();

                double[] allValues = ds.LoadFromDataFile(path);

                double[] numbers = ds.LoadFromDataFile(path);

                double[] filteredValues = allValues
                    .Where(x => x < 10)
                    .ToArray();

                dataGridViewResult_RID.Rows.Clear();

                foreach (double value in filteredValues)
                {
                    dataGridViewResult_RID.Rows.Add(
                        value.ToString("F3"));
                }

                DrawChart_RID(filteredValues);

                MessageBox.Show(
                    "Данные успешно загружены!\n" +
                    "Всего чисел: " + allValues.Length + "\n" +
                    "Чисел меньше 10: " + filteredValues.Length,
                    "Результат",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при чтении файла:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DrawChart_RID(double[] values)
        {
            int width = pictureBoxChart_RID.Width;
            int height = pictureBoxChart_RID.Height;

            Bitmap bitmap = new Bitmap(width, height);

            Graphics graphics = Graphics.FromImage(bitmap);

            graphics.Clear(Color.White);

            if (values.Length == 0)
            {
                graphics.DrawString(
                    "Нет чисел меньше 10",
                    new Font("Arial", 12),
                    Brushes.Black,
                    150,
                    150);

                pictureBoxChart_RID.Image?.Dispose();
                pictureBoxChart_RID.Image = bitmap;

                graphics.Dispose();
                return;
            }

            double min = Math.Min(0, values.Min());
            double max = Math.Max(0, values.Max());

            if (min == max)
            {
                max = 1;
            }

            int left = 45;
            int right = 20;
            int top = 25;
            int bottom = 40;

            int graphWidth = width - left - right;
            int graphHeight = height - top - bottom;

            double range = max - min;

            float zeroY = top +
                (float)(max / range * graphHeight);

            graphics.DrawLine(
                Pens.Black,
                left,
                zeroY,
                width - right,
                zeroY);

            graphics.DrawLine(
                Pens.Black,
                left,
                top,
                left,
                height - bottom);

            float barWidth = graphWidth / (float)values.Length * 0.6f;
            float step = graphWidth / (float)values.Length;

            Font font = new Font("Arial", 8);

            for (int i = 0; i < values.Length; i++)
            {
                float x = left + i * step + step * 0.2f;

                float y = top +
                    (float)((max - values[i]) / range * graphHeight);

                float barHeight = Math.Abs(zeroY - y);

                float barY = Math.Min(zeroY, y);

                RectangleF bar = new RectangleF(
                    x,
                    barY,
                    barWidth,
                    barHeight);

                graphics.FillRectangle(Brushes.SteelBlue, bar);

                graphics.DrawString(
                    values[i].ToString("F3"),
                    font,
                    Brushes.Black,
                    x - 5,
                    barY - 15);

                graphics.DrawString(
                    i.ToString(),
                    font,
                    Brushes.Black,
                    x,
                    height - bottom + 5);
            }

            pictureBoxChart_RID.Image?.Dispose();
            pictureBoxChart_RID.Image = bitmap;

            font.Dispose();
            graphics.Dispose();
        }

        private void buttonHelp_RID_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Разработчик: Рогович И.Д.\n" +
                "Группа: ИБКС6-26-1\n" +
                "Спринт 6 | Задание 6.5 | Вариант 13\n\n" +
                "Программа считывает данные из текстового файла, " +
                "отбирает числа меньше 10 и строит диаграмму.",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
