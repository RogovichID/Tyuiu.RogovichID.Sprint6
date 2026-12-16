
using Tyuiu.RogovichID.Sprint6.Task1.V28.Lib;

namespace Tyuiu.RogovichID.Sprint6.Task1.V28
{
    public partial class FormMain : Form
    {
        private readonly DataService ds = new DataService();

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonExecute_RID_Click(object sender, EventArgs e)
        {
            try
            {
                int startValue = int.Parse(textBoxStartValue_RID.Text);
                int stopValue = int.Parse(textBoxStopValue_RID.Text);

                if (startValue > stopValue)
                {
                    MessageBox.Show(
                        "Начальное значение не может быть больше конечного!",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                double[] result = ds.GetMassFunction(startValue, stopValue);

                textBoxResult_RID.Clear();

                for (int i = 0; i < result.Length; i++)
                {
                    int x = startValue + i;

                    textBoxResult_RID.AppendText(
                        $"x = {x}; F(x) = {result[i]:F2}" +
                        Environment.NewLine);
                }
            }
            catch
            {
                MessageBox.Show(
                    "Введите корректные целые числа!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_RID_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Задание выполнил: Рогович И.Д.\n" +
                "Спринт 6, Task 1, вариант 28.",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
