
using Tyuiu.RogovichID.Sprint6.Task4.V11.Lib;

namespace Tyuiu.RogovichID.Sprint6.Task4.V11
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
                DataService ds = new DataService();

                double[] result = ds.GetMassFunction(-5, 5);

                textBoxResult_RID.Clear();

                textBoxResult_RID.AppendText("X\tF(X)\r\n");
                textBoxResult_RID.AppendText("---------------------\r\n");

                for (int i = 0; i < result.Length; i++)
                {
                    int x = -5 + i;

                    textBoxResult_RID.AppendText(
                        x + "\t" + result[i].ToString("F2") + "\r\n");
                }

                DrawGraph_RID(result);

                string path = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "OutPutFileTask4V11.txt");

                System.Collections.Generic.List<string> lines =
                    new System.Collections.Generic.List<string>();

                lines.Add("X\tF(X)");

                for (int i = 0; i < result.Length; i++)
                {
                    int x = -5 + i;

                    lines.Add(x + "\t" + result[i].ToString("F2"));
                }

                System.IO.File.WriteAllLines(path, lines);

                MessageBox.Show(
                    "Расчёт выполнен успешно!\nФайл сохранён:\n" + path,
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DrawGraph_RID(double[] result)
        {
            int width = pictureBoxGraph_RID.Width;
            int height = pictureBoxGraph_RID.Height;

            System.Drawing.Bitmap bitmap =
                new System.Drawing.Bitmap(width, height);

            System.Drawing.Graphics graphics =
                System.Drawing.Graphics.FromImage(bitmap);

            graphics.Clear(Color.White);

            double minY = result.Min();
            double maxY = result.Max();

            if (minY == maxY)
            {
                minY -= 1;
                maxY += 1;
            }

            double padding = (maxY - minY) * 0.1;
            minY -= padding;
            maxY += padding;

            int margin = 30;

            int graphWidth = width - 2 * margin;
            int graphHeight = height - 2 * margin;

            System.Drawing.Pen axisPen =
                new System.Drawing.Pen(Color.Black, 1);

            System.Drawing.Pen graphPen =
                new System.Drawing.Pen(Color.Blue, 2);

            System.Drawing.Font font =
                new System.Drawing.Font("Arial", 8);

            float zeroX = margin + graphWidth / 2f;

            float zeroY = margin +
                (float)((maxY / (maxY - minY)) * graphHeight);

            graphics.DrawLine(
                axisPen,
                margin,
                zeroY,
                width - margin,
                zeroY);

            graphics.DrawLine(
                axisPen,
                zeroX,
                margin,
                zeroX,
                height - margin);

            for (int i = 0; i < result.Length; i++)
            {
                float px = margin + i * graphWidth / 10f;

                float py = margin +
                    (float)((maxY - result[i]) / (maxY - minY))
                    * graphHeight;

                graphics.DrawString(
                    (-5 + i).ToString(),
                    font,
                    System.Drawing.Brushes.Black,
                    px - 5,
                    zeroY + 5);
            }

            for (int i = 0; i < result.Length - 1; i++)
            {
                float x1 = margin + i * graphWidth / 10f;
                float y1 = margin +
                    (float)((maxY - result[i]) / (maxY - minY))
                    * graphHeight;

                float x2 = margin + (i + 1) * graphWidth / 10f;
                float y2 = margin +
                    (float)((maxY - result[i + 1]) / (maxY - minY))
                    * graphHeight;

                graphics.DrawLine(graphPen, x1, y1, x2, y2);
            }

            pictureBoxGraph_RID.Image?.Dispose();
            pictureBoxGraph_RID.Image = bitmap;

            axisPen.Dispose();
            graphPen.Dispose();
            font.Dispose();
            graphics.Dispose();
        }

        private void buttonHelp_RID_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
    "Таск 4 выполнил студент группы ИБКС6-26-1 Рогович Иван Дмитриевич"
);
        }
    }
}
