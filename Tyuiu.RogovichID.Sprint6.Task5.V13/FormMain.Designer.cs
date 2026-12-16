
namespace Tyuiu.RogovichID.Sprint6.Task5.V13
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
            labelCondition_RID = new Label();
            groupBoxCondition_RID = new GroupBox();
            groupBoxOutput_RID = new GroupBox();
            labelResult_RID = new Label();
            dataGridViewResult_RID = new DataGridView();
            ColumnValue_RID = new DataGridViewTextBoxColumn();
            pictureBoxChart_RID = new PictureBox();
            buttonExecute_RID = new Button();
            buttonHelp_RID = new Button();
            groupBoxCondition_RID.SuspendLayout();
            groupBoxOutput_RID.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_RID).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChart_RID).BeginInit();
            SuspendLayout();
            // 
            // labelCondition_RID
            // 
            labelCondition_RID.AutoSize = true;
            labelCondition_RID.Location = new Point(17, 40);
            labelCondition_RID.Name = "labelCondition_RID";
            labelCondition_RID.Size = new Size(691, 60);
            labelCondition_RID.TabIndex = 0;
            labelCondition_RID.Text = "Прочитать данные из файла InPutFileTask5V13.txt.\nВывести все числа меньше 10 в DataGridView.\nПостроить диаграмму по найденным значениям. Округлить вещественные числа до трёх знаков.";
            // 
            // groupBoxCondition_RID
            // 
            groupBoxCondition_RID.Controls.Add(labelCondition_RID);
            groupBoxCondition_RID.Location = new Point(14, 16);
            groupBoxCondition_RID.Margin = new Padding(3, 4, 3, 4);
            groupBoxCondition_RID.Name = "groupBoxCondition_RID";
            groupBoxCondition_RID.Padding = new Padding(3, 4, 3, 4);
            groupBoxCondition_RID.Size = new Size(980, 133);
            groupBoxCondition_RID.TabIndex = 0;
            groupBoxCondition_RID.TabStop = false;
            groupBoxCondition_RID.Text = "Условие";
            // 
            // groupBoxOutput_RID
            // 
            groupBoxOutput_RID.Controls.Add(labelResult_RID);
            groupBoxOutput_RID.Controls.Add(dataGridViewResult_RID);
            groupBoxOutput_RID.Location = new Point(14, 167);
            groupBoxOutput_RID.Margin = new Padding(3, 4, 3, 4);
            groupBoxOutput_RID.Name = "groupBoxOutput_RID";
            groupBoxOutput_RID.Padding = new Padding(3, 4, 3, 4);
            groupBoxOutput_RID.Size = new Size(980, 533);
            groupBoxOutput_RID.TabIndex = 1;
            groupBoxOutput_RID.TabStop = false;
            groupBoxOutput_RID.Text = "Вывод данных";
            // 
            // labelResult_RID
            // 
            labelResult_RID.AutoSize = true;
            labelResult_RID.Location = new Point(17, 40);
            labelResult_RID.Name = "labelResult_RID";
            labelResult_RID.Size = new Size(134, 20);
            labelResult_RID.TabIndex = 0;
            labelResult_RID.Text = "Числа меньше 10:";
            // 
            // dataGridViewResult_RID
            // 
            dataGridViewResult_RID.AllowUserToAddRows = false;
            dataGridViewResult_RID.AllowUserToDeleteRows = false;
            dataGridViewResult_RID.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult_RID.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_RID.Columns.AddRange(new DataGridViewColumn[] { ColumnValue_RID });
            dataGridViewResult_RID.Location = new Point(17, 80);
            dataGridViewResult_RID.Margin = new Padding(3, 4, 3, 4);
            dataGridViewResult_RID.Name = "dataGridViewResult_RID";
            dataGridViewResult_RID.ReadOnly = true;
            dataGridViewResult_RID.RowHeadersVisible = false;
            dataGridViewResult_RID.RowHeadersWidth = 51;
            dataGridViewResult_RID.Size = new Size(246, 427);
            dataGridViewResult_RID.TabIndex = 1;
            // 
            // ColumnValue_RID
            // 
            ColumnValue_RID.HeaderText = "Значение";
            ColumnValue_RID.MinimumWidth = 6;
            ColumnValue_RID.Name = "ColumnValue_RID";
            ColumnValue_RID.ReadOnly = true;
            // 
            // pictureBoxChart_RID
            // 
            pictureBoxChart_RID.BackColor = Color.White;
            pictureBoxChart_RID.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxChart_RID.Location = new Point(320, 193);
            pictureBoxChart_RID.Margin = new Padding(3, 4, 3, 4);
            pictureBoxChart_RID.Name = "pictureBoxChart_RID";
            pictureBoxChart_RID.Size = new Size(663, 432);
            pictureBoxChart_RID.TabIndex = 2;
            pictureBoxChart_RID.TabStop = false;
            // 
            // buttonExecute_RID
            // 
            buttonExecute_RID.Location = new Point(320, 633);
            buttonExecute_RID.Margin = new Padding(3, 4, 3, 4);
            buttonExecute_RID.Name = "buttonExecute_RID";
            buttonExecute_RID.Size = new Size(171, 53);
            buttonExecute_RID.TabIndex = 3;
            buttonExecute_RID.Text = "Выполнить";
            buttonExecute_RID.UseVisualStyleBackColor = true;
            buttonExecute_RID.Click += buttonExecute_RID_Click;
            // 
            // buttonHelp_RID
            // 
            buttonHelp_RID.Location = new Point(514, 633);
            buttonHelp_RID.Margin = new Padding(3, 4, 3, 4);
            buttonHelp_RID.Name = "buttonHelp_RID";
            buttonHelp_RID.Size = new Size(57, 53);
            buttonHelp_RID.TabIndex = 4;
            buttonHelp_RID.Text = "?";
            buttonHelp_RID.UseVisualStyleBackColor = true;
            buttonHelp_RID.Click += buttonHelp_RID_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1006, 733);
            Controls.Add(groupBoxCondition_RID);
            Controls.Add(pictureBoxChart_RID);
            Controls.Add(buttonExecute_RID);
            Controls.Add(buttonHelp_RID);
            Controls.Add(groupBoxOutput_RID);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormMain";
            Text = "Спринт 6 | Задание 6.5 | Вариант 13 | Рогович И.Д.";
            groupBoxCondition_RID.ResumeLayout(false);
            groupBoxCondition_RID.PerformLayout();
            groupBoxOutput_RID.ResumeLayout(false);
            groupBoxOutput_RID.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_RID).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChart_RID).EndInit();
            ResumeLayout(false);
        }

        private Label labelCondition_RID;
        private Label labelResult_RID;
        private GroupBox groupBoxCondition_RID;
        private GroupBox groupBoxOutput_RID;
        private DataGridView dataGridViewResult_RID;
        private DataGridViewTextBoxColumn ColumnValue_RID;
        private PictureBox pictureBoxChart_RID;
        private Button buttonExecute_RID;
        private Button buttonHelp_RID;
    }
}
