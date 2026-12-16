
using Tyuiu.RogovichID.Sprint6.Task3.V1.Lib;

namespace Tyuiu.RogovichID.Sprint6.Task3.V1
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            int[,] matrix =
            {
                { 25, 20, 28, 2, 6 },
                { 19, 9, 18, -7, 24 },
                { 21, 16, 5, -7, -8 },
                { 30, -13, 1, -15, 2 },
                { 31, 9, -3, -9, -18 }
            };

            for (int i = 0; i < 5; i++)
            {
                dataGridViewInput_RID.Rows.Add(
                    matrix[i, 0],
                    matrix[i, 1],
                    matrix[i, 2],
                    matrix[i, 3],
                    matrix[i, 4]);
            }
        }

        private void buttonExecute_RID_Click(object sender, EventArgs e)
        {
            try
            {
                int[,] matrix = new int[5, 5];

                for (int i = 0; i < 5; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        matrix[i, j] = Convert.ToInt32(
                            dataGridViewInput_RID.Rows[i].Cells[j].Value);
                    }
                }

                DataService ds = new DataService();

                int[,] result = ds.Calculate(matrix);

                dataGridViewResult_RID.Rows.Clear();

                for (int i = 0; i < 5; i++)
                {
                    dataGridViewResult_RID.Rows.Add(
                        result[i, 0],
                        result[i, 1],
                        result[i, 2],
                        result[i, 3],
                        result[i, 4]);
                }
            }
            catch
            {
                MessageBox.Show(
                    "Проверьте правильность введённых данных!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_RID_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 3 выполнил студент группы ИБКС6-26-1 Рогович Иван Дмитриевич"
            );
        }
    }
}
