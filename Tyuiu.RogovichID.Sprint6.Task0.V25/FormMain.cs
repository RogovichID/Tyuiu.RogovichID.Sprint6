
using Tyuiu.RogovichID.Sprint6.Task0.V25.Lib;

namespace Tyuiu.RogovichID.Sprint6.Task0.V25
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonCalculate_RID_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();

            try
            {
                int x = Convert.ToInt32(textBoxVarX_RID.Text);

                double result = ds.Calculate(x);

                textBoxResultOutPut_RID.Text = result.ToString("F3");
            }
            catch
            {
                MessageBox.Show(
                    "Введены неверно данные",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void textBoxVarX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar < '0' || e.KeyChar > '9') &&
                e.KeyChar != 8 &&
                e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 0 выполнил студент группы ИБКС6-26-1 Рогович Иван Дмитриевич"
            );
        }
    }
}
