
using Tyuiu.RogovichID.Sprint6.Task7.V17.Lib;

namespace Tyuiu.RogovichID.Sprint6.Task7.V17
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        int[,] matrix;

        private void buttonOpen_RID_Click(object sender, EventArgs e)
        {
            openFileDialogTask_RID.ShowDialog();

            string path = openFileDialogTask_RID.FileName;

            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            matrix = ds.GetMatrix(path);

            dataGridViewIn_RID.RowCount = matrix.GetLength(0);
            dataGridViewIn_RID.ColumnCount = matrix.GetLength(1);

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    dataGridViewIn_RID.Rows[i].Cells[j].Value = matrix[i, j];
                }
            }

            int[,] result = (int[,])matrix.Clone();

            if (result.GetLength(0) > 1)
            {
                for (int j = 0; j < result.GetLength(1); j++)
                {
                    if (result[1, j] % 2 == 0)
                    {
                        result[1, j] = 4;
                    }
                }
            }

            dataGridViewOut_RID.RowCount = result.GetLength(0);
            dataGridViewOut_RID.ColumnCount = result.GetLength(1);

            for (int i = 0; i < result.GetLength(0); i++)
            {
                for (int j = 0; j < result.GetLength(1); j++)
                {
                    dataGridViewOut_RID.Rows[i].Cells[j].Value = result[i, j];
                }
            }

            matrix = result;
        }

        private void buttonSave_RID_Click(object sender, EventArgs e)
        {
            if (matrix == null)
            {
                MessageBox.Show("Сначала загрузите файл!");
                return;
            }

            saveFileDialogTask_RID.FileName = "OutPutFileTask7.csv";
            saveFileDialogTask_RID.Filter = "CSV files (*.csv)|*.csv";

            if (saveFileDialogTask_RID.ShowDialog() == DialogResult.OK)
            {
                List<string> lines = new List<string>();

                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    List<string> row = new List<string>();

                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        row.Add(matrix[i, j].ToString());
                    }

                    lines.Add(string.Join(",", row));
                }

                File.WriteAllLines(
                    saveFileDialogTask_RID.FileName,
                    lines
                );

                MessageBox.Show("Файл успешно сохранён!");
            }
        }

        private void buttonHelp_RID_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
    "Таск 7 выполнил студент группы ИБКС6-26-1 Рогович Иван Дмитриевич"
);
        }
    }
}
