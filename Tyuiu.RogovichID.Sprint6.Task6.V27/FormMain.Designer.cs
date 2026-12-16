
namespace Tyuiu.RogovichID.Sprint6.Task6.V27
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private Label labelIn_RID;
        private Label labelOut_RID;
        private TextBox textBoxIn_RID;
        private TextBox textBoxOut_RID;
        private Button buttonOpenFile_RID;
        private Button buttonDone_RID;
        private Button buttonHelp_RID;
        private OpenFileDialog openFileDialogTask_RID;
        private GroupBox groupBoxInput_RID;
        private GroupBox groupBoxOutput_RID;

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
            labelIn_RID = new Label();
            labelOut_RID = new Label();
            textBoxIn_RID = new TextBox();
            textBoxOut_RID = new TextBox();
            buttonOpenFile_RID = new Button();
            buttonDone_RID = new Button();
            buttonHelp_RID = new Button();
            openFileDialogTask_RID = new OpenFileDialog();
            groupBoxInput_RID = new GroupBox();
            groupBoxOutput_RID = new GroupBox();
            groupBoxInput_RID.SuspendLayout();
            groupBoxOutput_RID.SuspendLayout();
            SuspendLayout();
            // 
            // labelIn_RID
            // 
            labelIn_RID.AutoSize = true;
            labelIn_RID.Location = new Point(15, 30);
            labelIn_RID.Name = "labelIn_RID";
            labelIn_RID.Size = new Size(121, 20);
            labelIn_RID.TabIndex = 0;
            labelIn_RID.Text = "Исходный текст:";
            // 
            // labelOut_RID
            // 
            labelOut_RID.AutoSize = true;
            labelOut_RID.Location = new Point(15, 30);
            labelOut_RID.Name = "labelOut_RID";
            labelOut_RID.Size = new Size(207, 20);
            labelOut_RID.TabIndex = 0;
            labelOut_RID.Text = "Слова, содержащие букву Н:";
            // 
            // textBoxIn_RID
            // 
            textBoxIn_RID.Location = new Point(15, 60);
            textBoxIn_RID.Multiline = true;
            textBoxIn_RID.Name = "textBoxIn_RID";
            textBoxIn_RID.ReadOnly = true;
            textBoxIn_RID.ScrollBars = ScrollBars.Vertical;
            textBoxIn_RID.Size = new Size(425, 340);
            textBoxIn_RID.TabIndex = 1;
            // 
            // textBoxOut_RID
            // 
            textBoxOut_RID.Location = new Point(15, 60);
            textBoxOut_RID.Multiline = true;
            textBoxOut_RID.Name = "textBoxOut_RID";
            textBoxOut_RID.ReadOnly = true;
            textBoxOut_RID.ScrollBars = ScrollBars.Vertical;
            textBoxOut_RID.Size = new Size(425, 340);
            textBoxOut_RID.TabIndex = 1;
            // 
            // buttonOpenFile_RID
            // 
            buttonOpenFile_RID.Location = new Point(20, 500);
            buttonOpenFile_RID.Name = "buttonOpenFile_RID";
            buttonOpenFile_RID.Size = new Size(180, 45);
            buttonOpenFile_RID.TabIndex = 3;
            buttonOpenFile_RID.Text = "Открыть файл";
            buttonOpenFile_RID.UseVisualStyleBackColor = true;
            buttonOpenFile_RID.Click += buttonOpenFile_RID_Click;
            // 
            // buttonDone_RID
            // 
            buttonDone_RID.Location = new Point(618, 500);
            buttonDone_RID.Name = "buttonDone_RID";
            buttonDone_RID.Size = new Size(180, 45);
            buttonDone_RID.TabIndex = 4;
            buttonDone_RID.Text = "Выполнить";
            buttonDone_RID.UseVisualStyleBackColor = true;
            buttonDone_RID.Click += buttonDone_RID_Click;
            // 
            // buttonHelp_RID
            // 
            buttonHelp_RID.Location = new Point(804, 500);
            buttonHelp_RID.Name = "buttonHelp_RID";
            buttonHelp_RID.Size = new Size(80, 45);
            buttonHelp_RID.TabIndex = 5;
            buttonHelp_RID.Text = "?";
            buttonHelp_RID.UseVisualStyleBackColor = true;
            buttonHelp_RID.Click += buttonHelp_RID_Click;
            // 
            // openFileDialogTask_RID
            // 
            openFileDialogTask_RID.FileName = "InPutFileTask6V27.txt";
            // 
            // groupBoxInput_RID
            // 
            groupBoxInput_RID.Controls.Add(labelIn_RID);
            groupBoxInput_RID.Controls.Add(textBoxIn_RID);
            groupBoxInput_RID.Location = new Point(20, 50);
            groupBoxInput_RID.Name = "groupBoxInput_RID";
            groupBoxInput_RID.Size = new Size(460, 420);
            groupBoxInput_RID.TabIndex = 1;
            groupBoxInput_RID.TabStop = false;
            groupBoxInput_RID.Text = "Ввод данных";
            // 
            // groupBoxOutput_RID
            // 
            groupBoxOutput_RID.Controls.Add(labelOut_RID);
            groupBoxOutput_RID.Controls.Add(textBoxOut_RID);
            groupBoxOutput_RID.Location = new Point(500, 50);
            groupBoxOutput_RID.Name = "groupBoxOutput_RID";
            groupBoxOutput_RID.Size = new Size(460, 420);
            groupBoxOutput_RID.TabIndex = 2;
            groupBoxOutput_RID.TabStop = false;
            groupBoxOutput_RID.Text = "Вывод данных";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 580);
            Controls.Add(groupBoxInput_RID);
            Controls.Add(groupBoxOutput_RID);
            Controls.Add(buttonOpenFile_RID);
            Controls.Add(buttonDone_RID);
            Controls.Add(buttonHelp_RID);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 6 | Вариант 27 | Рогович И.Д.";
            groupBoxInput_RID.ResumeLayout(false);
            groupBoxInput_RID.PerformLayout();
            groupBoxOutput_RID.ResumeLayout(false);
            groupBoxOutput_RID.PerformLayout();
            ResumeLayout(false);
        }
    }
}
