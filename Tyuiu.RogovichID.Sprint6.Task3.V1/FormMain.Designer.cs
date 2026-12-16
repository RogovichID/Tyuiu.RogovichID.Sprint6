
namespace Tyuiu.RogovichID.Sprint6.Task3.V1
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            groupBoxCondition_RID = new GroupBox();
            labelCondition_RID = new Label();
            groupBoxInput_RID = new GroupBox();
            dataGridViewInput_RID = new DataGridView();
            groupBoxOutput_RID = new GroupBox();
            dataGridViewResult_RID = new DataGridView();
            buttonExecute_RID = new Button();
            buttonHelp_RID = new Button();

            groupBoxCondition_RID.SuspendLayout();
            groupBoxInput_RID.SuspendLayout();
            groupBoxOutput_RID.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput_RID).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_RID).BeginInit();
            SuspendLayout();

            // groupBoxCondition_RID
            groupBoxCondition_RID.Controls.Add(labelCondition_RID);
            groupBoxCondition_RID.Location = new Point(12, 12);
            groupBoxCondition_RID.Name = "groupBoxCondition_RID";
            groupBoxCondition_RID.Size = new Size(960, 120);
            groupBoxCondition_RID.TabIndex = 0;
            groupBoxCondition_RID.TabStop = false;
            groupBoxCondition_RID.Text = "Условие";

            // labelCondition_RID
            labelCondition_RID.AutoSize = false;
            labelCondition_RID.Location = new Point(15, 25);
            labelCondition_RID.Name = "labelCondition_RID";
            labelCondition_RID.Size = new Size(925, 80);
            labelCondition_RID.TabIndex = 0;
            labelCondition_RID.Text = "Дан массив размером 5 на 5 элементов. Выполнить сортировку строк по возрастанию значений первого столбца. Результат вывести в DataGridView.";

            // groupBoxInput_RID
            groupBoxInput_RID.Controls.Add(dataGridViewInput_RID);
            groupBoxInput_RID.Location = new Point(12, 145);
            groupBoxInput_RID.Name = "groupBoxInput_RID";
            groupBoxInput_RID.Size = new Size(470, 330);
            groupBoxInput_RID.TabIndex = 1;
            groupBoxInput_RID.TabStop = false;
            groupBoxInput_RID.Text = "Исходная матрица";

            // dataGridViewInput_RID
            dataGridViewInput_RID.AllowUserToAddRows = false;
            dataGridViewInput_RID.AllowUserToDeleteRows = false;
            dataGridViewInput_RID.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewInput_RID.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInput_RID.Location = new Point(15, 30);
            dataGridViewInput_RID.Name = "dataGridViewInput_RID";
            dataGridViewInput_RID.RowHeadersVisible = false;
            dataGridViewInput_RID.Size = new Size(440, 280);
            dataGridViewInput_RID.TabIndex = 0;

            dataGridViewInput_RID.Columns.Add("InputColumn1_RID", "1");
            dataGridViewInput_RID.Columns.Add("InputColumn2_RID", "2");
            dataGridViewInput_RID.Columns.Add("InputColumn3_RID", "3");
            dataGridViewInput_RID.Columns.Add("InputColumn4_RID", "4");
            dataGridViewInput_RID.Columns.Add("InputColumn5_RID", "5");

            // groupBoxOutput_RID
            groupBoxOutput_RID.Controls.Add(dataGridViewResult_RID);
            groupBoxOutput_RID.Location = new Point(502, 145);
            groupBoxOutput_RID.Name = "groupBoxOutput_RID";
            groupBoxOutput_RID.Size = new Size(470, 330);
            groupBoxOutput_RID.TabIndex = 2;
            groupBoxOutput_RID.TabStop = false;
            groupBoxOutput_RID.Text = "Отсортированная матрица";

            // dataGridViewResult_RID
            dataGridViewResult_RID.AllowUserToAddRows = false;
            dataGridViewResult_RID.AllowUserToDeleteRows = false;
            dataGridViewResult_RID.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult_RID.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_RID.Location = new Point(15, 30);
            dataGridViewResult_RID.Name = "dataGridViewResult_RID";
            dataGridViewResult_RID.ReadOnly = true;
            dataGridViewResult_RID.RowHeadersVisible = false;
            dataGridViewResult_RID.Size = new Size(440, 280);
            dataGridViewResult_RID.TabIndex = 0;

            dataGridViewResult_RID.Columns.Add("ResultColumn1_RID", "1");
            dataGridViewResult_RID.Columns.Add("ResultColumn2_RID", "2");
            dataGridViewResult_RID.Columns.Add("ResultColumn3_RID", "3");
            dataGridViewResult_RID.Columns.Add("ResultColumn4_RID", "4");
            dataGridViewResult_RID.Columns.Add("ResultColumn5_RID", "5");

            // buttonExecute_RID
            buttonExecute_RID.Location = new Point(502, 495);
            buttonExecute_RID.Name = "buttonExecute_RID";
            buttonExecute_RID.Size = new Size(180, 45);
            buttonExecute_RID.TabIndex = 3;
            buttonExecute_RID.Text = "Выполнить";
            buttonExecute_RID.UseVisualStyleBackColor = true;
            buttonExecute_RID.Click += buttonExecute_RID_Click;

            // buttonHelp_RID
            buttonHelp_RID.Location = new Point(702, 495);
            buttonHelp_RID.Name = "buttonHelp_RID";
            buttonHelp_RID.Size = new Size(45, 45);
            buttonHelp_RID.TabIndex = 4;
            buttonHelp_RID.Text = "?";
            buttonHelp_RID.UseVisualStyleBackColor = true;
            buttonHelp_RID.Click += buttonHelp_RID_Click;

            // FormMain
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(990, 565);
            Controls.Add(buttonHelp_RID);
            Controls.Add(buttonExecute_RID);
            Controls.Add(groupBoxOutput_RID);
            Controls.Add(groupBoxInput_RID);
            Controls.Add(groupBoxCondition_RID);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Задание #6.3 | Вариант #1 | Рогович И.Д.";

            groupBoxCondition_RID.ResumeLayout(false);
            groupBoxInput_RID.ResumeLayout(false);
            groupBoxOutput_RID.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput_RID).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_RID).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBoxCondition_RID;
        private Label labelCondition_RID;
        private GroupBox groupBoxInput_RID;
        private DataGridView dataGridViewInput_RID;
        private GroupBox groupBoxOutput_RID;
        private DataGridView dataGridViewResult_RID;
        private Button buttonExecute_RID;
        private Button buttonHelp_RID;
    }
}
