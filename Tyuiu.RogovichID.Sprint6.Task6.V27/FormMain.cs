
using Tyuiu.RogovichID.Sprint6.Task6.V27.Lib;

namespace Tyuiu.RogovichID.Sprint6.Task6.V27
{
    public partial class FormMain : Form
    {
        private readonly DataService ds = new DataService();
        private string path = "";

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonOpenFile_RID_Click(object sender, EventArgs e)
        {
            openFileDialogTask_RID.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (openFileDialogTask_RID.ShowDialog() == DialogResult.OK)
            {
                path = openFileDialogTask_RID.FileName;
                textBoxIn_RID.Text = File.ReadAllText(path);
            }
        }

        private void buttonDone_RID_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                MessageBox.Show("Сначала выберите текстовый файл!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            textBoxOut_RID.Text = ds.CollectTextFromFile(path);
        }

        private void buttonHelp_RID_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Задание: найти все слова, содержащие букву Н.\n\nВыполнил: Рогович И.Д.",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
