
namespace Tyuiu.RogovichID.Sprint6.Task2.V6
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxCondition_RID = new GroupBox();
            labelCondition_RID = new Label();
            groupBoxInput_RID = new GroupBox();
            labelStart_RID = new Label();
            labelStop_RID = new Label();
            textBoxStart_RID = new TextBox();
            textBoxStop_RID = new TextBox();
            groupBoxOutput_RID = new GroupBox();
            dataGridViewResult_RID = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            buttonExecute_RID = new Button();
            buttonHelp_RID = new Button();
            groupBoxCondition_RID.SuspendLayout();
            groupBoxInput_RID.SuspendLayout();
            groupBoxOutput_RID.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_RID).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_RID
            // 
            groupBoxCondition_RID.Controls.Add(labelCondition_RID);
            groupBoxCondition_RID.Location = new Point(12, 12);
            groupBoxCondition_RID.Name = "groupBoxCondition_RID";
            groupBoxCondition_RID.Size = new Size(760, 145);
            groupBoxCondition_RID.TabIndex = 0;
            groupBoxCondition_RID.TabStop = false;
            groupBoxCondition_RID.Text = "Условие";
            // 
            // labelCondition_RID
            // 
            labelCondition_RID.Location = new Point(15, 25);
            labelCondition_RID.Name = "labelCondition_RID";
            labelCondition_RID.Size = new Size(730, 105);
            labelCondition_RID.TabIndex = 0;
            labelCondition_RID.Text = resources.GetString("labelCondition_RID.Text");
            // 
            // groupBoxInput_RID
            // 
            groupBoxInput_RID.Controls.Add(labelStart_RID);
            groupBoxInput_RID.Controls.Add(labelStop_RID);
            groupBoxInput_RID.Controls.Add(textBoxStart_RID);
            groupBoxInput_RID.Controls.Add(textBoxStop_RID);
            groupBoxInput_RID.Location = new Point(12, 170);
            groupBoxInput_RID.Name = "groupBoxInput_RID";
            groupBoxInput_RID.Size = new Size(300, 150);
            groupBoxInput_RID.TabIndex = 1;
            groupBoxInput_RID.TabStop = false;
            groupBoxInput_RID.Text = "Ввод данных";
            // 
            // labelStart_RID
            // 
            labelStart_RID.AutoSize = true;
            labelStart_RID.Location = new Point(15, 35);
            labelStart_RID.Name = "labelStart_RID";
            labelStart_RID.Size = new Size(77, 20);
            labelStart_RID.TabIndex = 0;
            labelStart_RID.Text = "Начало X:";
            // 
            // labelStop_RID
            // 
            labelStop_RID.AutoSize = true;
            labelStop_RID.Location = new Point(15, 85);
            labelStop_RID.Name = "labelStop_RID";
            labelStop_RID.Size = new Size(69, 20);
            labelStop_RID.TabIndex = 2;
            labelStop_RID.Text = "Конец X:";
            // 
            // textBoxStart_RID
            // 
            textBoxStart_RID.Location = new Point(150, 32);
            textBoxStart_RID.Name = "textBoxStart_RID";
            textBoxStart_RID.Size = new Size(120, 27);
            textBoxStart_RID.TabIndex = 1;
            textBoxStart_RID.Text = "-5";
            // 
            // textBoxStop_RID
            // 
            textBoxStop_RID.Location = new Point(150, 82);
            textBoxStop_RID.Name = "textBoxStop_RID";
            textBoxStop_RID.Size = new Size(120, 27);
            textBoxStop_RID.TabIndex = 3;
            textBoxStop_RID.Text = "5";
            // 
            // groupBoxOutput_RID
            // 
            groupBoxOutput_RID.Controls.Add(dataGridViewResult_RID);
            groupBoxOutput_RID.Location = new Point(330, 170);
            groupBoxOutput_RID.Name = "groupBoxOutput_RID";
            groupBoxOutput_RID.Size = new Size(442, 280);
            groupBoxOutput_RID.TabIndex = 2;
            groupBoxOutput_RID.TabStop = false;
            groupBoxOutput_RID.Text = "Вывод данных";
            // 
            // dataGridViewResult_RID
            // 
            dataGridViewResult_RID.AllowUserToAddRows = false;
            dataGridViewResult_RID.AllowUserToDeleteRows = false;
            dataGridViewResult_RID.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult_RID.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_RID.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2 });
            dataGridViewResult_RID.Location = new Point(10, 25);
            dataGridViewResult_RID.Name = "dataGridViewResult_RID";
            dataGridViewResult_RID.ReadOnly = true;
            dataGridViewResult_RID.RowHeadersVisible = false;
            dataGridViewResult_RID.RowHeadersWidth = 51;
            dataGridViewResult_RID.Size = new Size(420, 240);
            dataGridViewResult_RID.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "X";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "F(X)";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // buttonExecute_RID
            // 
            buttonExecute_RID.Location = new Point(340, 456);
            buttonExecute_RID.Name = "buttonExecute_RID";
            buttonExecute_RID.Size = new Size(180, 45);
            buttonExecute_RID.TabIndex = 3;
            buttonExecute_RID.Text = "Выполнить";
            buttonExecute_RID.UseVisualStyleBackColor = true;
            buttonExecute_RID.Click += buttonExecute_RID_Click;
            // 
            // buttonHelp_RID
            // 
            buttonHelp_RID.Location = new Point(526, 456);
            buttonHelp_RID.Name = "buttonHelp_RID";
            buttonHelp_RID.Size = new Size(47, 45);
            buttonHelp_RID.TabIndex = 4;
            buttonHelp_RID.Text = "?";
            buttonHelp_RID.UseVisualStyleBackColor = true;
            buttonHelp_RID.Click += buttonHelp_RID_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(790, 530);
            Controls.Add(buttonExecute_RID);
            Controls.Add(groupBoxOutput_RID);
            Controls.Add(groupBoxInput_RID);
            Controls.Add(groupBoxCondition_RID);
            Controls.Add(buttonHelp_RID);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Задание #6.2 | Вариант #6 | Рогович И.Д.";
            groupBoxCondition_RID.ResumeLayout(false);
            groupBoxInput_RID.ResumeLayout(false);
            groupBoxInput_RID.PerformLayout();
            groupBoxOutput_RID.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_RID).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBoxCondition_RID;
        private Label labelCondition_RID;
        private GroupBox groupBoxInput_RID;
        private Label labelStart_RID;
        private Label labelStop_RID;
        private TextBox textBoxStart_RID;
        private TextBox textBoxStop_RID;
        private GroupBox groupBoxOutput_RID;
        private DataGridView dataGridViewResult_RID;
        private Button buttonExecute_RID;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private Button buttonHelp_RID;

    }
}
