
namespace Tyuiu.RogovichID.Sprint6.Task7.V17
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
            dataGridViewIn_RID = new DataGridView();
            groupBoxOutput_RID = new GroupBox();
            dataGridViewOut_RID = new DataGridView();
            buttonOpen_RID = new Button();
            buttonSave_RID = new Button();
            buttonHelp_RID = new Button();
            openFileDialogTask_RID = new OpenFileDialog();
            saveFileDialogTask_RID = new SaveFileDialog();

            groupBoxCondition_RID.SuspendLayout();
            groupBoxInput_RID.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_RID).BeginInit();
            groupBoxOutput_RID.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_RID).BeginInit();
            SuspendLayout();

            // groupBoxCondition_RID
            groupBoxCondition_RID.Controls.Add(labelCondition_RID);
            groupBoxCondition_RID.Location = new Point(12, 12);
            groupBoxCondition_RID.Name = "groupBoxCondition_RID";
            groupBoxCondition_RID.Size = new Size(860, 110);
            groupBoxCondition_RID.TabIndex = 0;
            groupBoxCondition_RID.TabStop = false;
            groupBoxCondition_RID.Text = "Условие";

            // labelCondition_RID
            labelCondition_RID.AutoSize = false;
            labelCondition_RID.Location = new Point(15, 25);
            labelCondition_RID.Name = "labelCondition_RID";
            labelCondition_RID.Size = new Size(825, 70);
            labelCondition_RID.TabIndex = 0;
            labelCondition_RID.Text =
                "Дан CSV-файл, содержащий матрицу целочисленных значений. " +
                "Загрузить файл через OpenFileDialog в dataGridViewIn. " +
                "Во второй строке заменить все чётные числа на 4. " +
                "Результат вывести в dataGridViewOut и сохранить в CSV-файл.";

            // groupBoxInput_RID
            groupBoxInput_RID.Controls.Add(dataGridViewIn_RID);
            groupBoxInput_RID.Location = new Point(12, 135);
            groupBoxInput_RID.Name = "groupBoxInput_RID";
            groupBoxInput_RID.Size = new Size(420, 290);
            groupBoxInput_RID.TabIndex = 1;
            groupBoxInput_RID.TabStop = false;
            groupBoxInput_RID.Text = "Ввод данных";

            // dataGridViewIn_RID
            dataGridViewIn_RID.AllowUserToAddRows = false;
            dataGridViewIn_RID.AllowUserToDeleteRows = false;
            dataGridViewIn_RID.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewIn_RID.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_RID.Location = new Point(10, 25);
            dataGridViewIn_RID.Name = "dataGridViewIn_RID";
            dataGridViewIn_RID.ReadOnly = true;
            dataGridViewIn_RID.RowHeadersWidth = 50;
            dataGridViewIn_RID.Size = new Size(400, 250);
            dataGridViewIn_RID.TabIndex = 0;

            // groupBoxOutput_RID
            groupBoxOutput_RID.Controls.Add(dataGridViewOut_RID);
            groupBoxOutput_RID.Location = new Point(452, 135);
            groupBoxOutput_RID.Name = "groupBoxOutput_RID";
            groupBoxOutput_RID.Size = new Size(420, 290);
            groupBoxOutput_RID.TabIndex = 2;
            groupBoxOutput_RID.TabStop = false;
            groupBoxOutput_RID.Text = "Вывод данных";

            // dataGridViewOut_RID
            dataGridViewOut_RID.AllowUserToAddRows = false;
            dataGridViewOut_RID.AllowUserToDeleteRows = false;
            dataGridViewOut_RID.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut_RID.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_RID.Location = new Point(10, 25);
            dataGridViewOut_RID.Name = "dataGridViewOut_RID";
            dataGridViewOut_RID.ReadOnly = true;
            dataGridViewOut_RID.RowHeadersWidth = 50;
            dataGridViewOut_RID.Size = new Size(400, 250);
            dataGridViewOut_RID.TabIndex = 0;

            // buttonOpen_RID
            buttonOpen_RID.Location = new Point(12, 445);
            buttonOpen_RID.Name = "buttonOpen_RID";
            buttonOpen_RID.Size = new Size(180, 40);
            buttonOpen_RID.TabIndex = 3;
            buttonOpen_RID.Text = "Открыть файл";
            buttonOpen_RID.UseVisualStyleBackColor = true;
            buttonOpen_RID.Click += buttonOpen_RID_Click;

            // buttonSave_RID
            buttonSave_RID.Location = new Point(692, 445);
            buttonSave_RID.Name = "buttonSave_RID";
            buttonSave_RID.Size = new Size(180, 40);
            buttonSave_RID.TabIndex = 4;
            buttonSave_RID.Text = "Сохранить результат";
            buttonSave_RID.UseVisualStyleBackColor = true;
            buttonSave_RID.Click += buttonSave_RID_Click;

            // buttonHelp_RID
            buttonHelp_RID.Location = new Point(452, 445);
            buttonHelp_RID.Name = "buttonHelp_RID";
            buttonHelp_RID.Size = new Size(45, 40);
            buttonHelp_RID.TabIndex = 5;
            buttonHelp_RID.Text = "?";
            buttonHelp_RID.UseVisualStyleBackColor = true;
            buttonHelp_RID.Click += buttonHelp_RID_Click;

            // openFileDialogTask_RID
            openFileDialogTask_RID.Filter =
                "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            openFileDialogTask_RID.Title = "Выберите CSV-файл";

            // saveFileDialogTask_RID
            saveFileDialogTask_RID.DefaultExt = "csv";
            saveFileDialogTask_RID.Filter =
                "CSV files (*.csv)|*.csv";
            saveFileDialogTask_RID.FileName = "OutPutFileTask7.csv";
            saveFileDialogTask_RID.Title = "Сохранить результат";

            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 510);
            Controls.Add(buttonHelp_RID);
            Controls.Add(buttonSave_RID);
            Controls.Add(buttonOpen_RID);
            Controls.Add(groupBoxOutput_RID);
            Controls.Add(groupBoxInput_RID);
            Controls.Add(groupBoxCondition_RID);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Такс 7 | Вариант 17 | Рогович И.Д.";

            groupBoxCondition_RID.ResumeLayout(false);
            groupBoxInput_RID.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_RID).EndInit();
            groupBoxOutput_RID.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_RID).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBoxCondition_RID;
        private Label labelCondition_RID;
        private GroupBox groupBoxInput_RID;
        private DataGridView dataGridViewIn_RID;
        private GroupBox groupBoxOutput_RID;
        private DataGridView dataGridViewOut_RID;
        private Button buttonOpen_RID;
        private Button buttonSave_RID;
        private Button buttonHelp_RID;
        private OpenFileDialog openFileDialogTask_RID;
        private SaveFileDialog saveFileDialogTask_RID;
    }
}
