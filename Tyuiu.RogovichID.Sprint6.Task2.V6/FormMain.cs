
using Tyuiu.RogovichID.Sprint6.Task2.V6.Lib;

namespace Tyuiu.RogovichID.Sprint6.Task2.V6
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
                int startValue = Convert.ToInt32(textBoxStart_RID.Text);
                int stopValue = Convert.ToInt32(textBoxStop_RID.Text);

                if (startValue > stopValue)
                {
                    MessageBox.Show(
                        "Начальное значение не может быть больше конечного!",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                DataService ds = new DataService();

                double[] result = ds.GetMassFunction(startValue, stopValue);

                dataGridViewResult_RID.Rows.Clear();

                for (int i = 0; i < result.Length; i++)
                {
                    int x = startValue + i;

                    dataGridViewResult_RID.Rows.Add(
                        x,
                        result[i].ToString("F2"));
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
                "Спринт 6, Task 2, вариант 6.",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
