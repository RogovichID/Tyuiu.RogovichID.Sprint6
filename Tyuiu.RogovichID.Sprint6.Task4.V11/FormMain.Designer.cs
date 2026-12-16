
namespace Tyuiu.RogovichID.Sprint6.Task4.V11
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
            labelResult_RID = new Label();
            textBoxResult_RID = new TextBox();
            buttonExecute_RID = new Button();
            buttonHelp_RID = new Button();
            pictureBoxGraph_RID = new PictureBox();
            groupBoxCondition_RID = new GroupBox();
            groupBoxOutput_RID = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGraph_RID).BeginInit();
            groupBoxCondition_RID.SuspendLayout();
            groupBoxOutput_RID.SuspendLayout();
            SuspendLayout();

            // labelCondition_RID
            labelCondition_RID.AutoSize = true;
            labelCondition_RID.Location = new Point(15, 30);
            labelCondition_RID.Name = "labelCondition_RID";
            labelCondition_RID.Size = new Size(450, 60);
            labelCondition_RID.Text = "Вычислить функцию F(x) = cos(x) + sin(x)/(2-2x) - 4x.\n" +
                "Диапазон: [-5; 5], шаг: 1.\n" +
                "Округлить до двух знаков после запятой.";

            // groupBoxCondition_RID
            groupBoxCondition_RID.Controls.Add(labelCondition_RID);
            groupBoxCondition_RID.Location = new Point(12, 12);
            groupBoxCondition_RID.Name = "groupBoxCondition_RID";
            groupBoxCondition_RID.Size = new Size(600, 115);
            groupBoxCondition_RID.Text = "Условие";

            // labelResult_RID
            labelResult_RID.AutoSize = true;
            labelResult_RID.Location = new Point(15, 30);
            labelResult_RID.Name = "labelResult_RID";
            labelResult_RID.Size = new Size(70, 20);
            labelResult_RID.Text = "Результат:";

            // textBoxResult_RID
            textBoxResult_RID.Location = new Point(15, 55);
            textBoxResult_RID.Multiline = true;
            textBoxResult_RID.ScrollBars = ScrollBars.Vertical;
            textBoxResult_RID.Name = "textBoxResult_RID";
            textBoxResult_RID.Size = new Size(250, 300);
            textBoxResult_RID.ReadOnly = true;

            // groupBoxOutput_RID
            groupBoxOutput_RID.Controls.Add(labelResult_RID);
            groupBoxOutput_RID.Controls.Add(textBoxResult_RID);
            groupBoxOutput_RID.Location = new Point(12, 140);
            groupBoxOutput_RID.Name = "groupBoxOutput_RID";
            groupBoxOutput_RID.Size = new Size(285, 380);
            groupBoxOutput_RID.Text = "Вывод данных";

            // pictureBoxGraph_RID
            pictureBoxGraph_RID.Location = new Point(310, 165);
            pictureBoxGraph_RID.Name = "pictureBoxGraph_RID";
            pictureBoxGraph_RID.Size = new Size(500, 300);
            pictureBoxGraph_RID.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxGraph_RID.BackColor = Color.White;

            // buttonExecute_RID
            buttonExecute_RID.Location = new Point(310, 475);
            buttonExecute_RID.Name = "buttonExecute_RID";
            buttonExecute_RID.Size = new Size(180, 40);
            buttonExecute_RID.Text = "Выполнить";
            buttonExecute_RID.UseVisualStyleBackColor = true;
            buttonExecute_RID.Click += buttonExecute_RID_Click;

            // buttonHelp_RID
            buttonHelp_RID.Location = new Point(510, 475);
            buttonHelp_RID.Name = "buttonHelp_RID";
            buttonHelp_RID.Size = new Size(50, 40);
            buttonHelp_RID.Text = "?";
            buttonHelp_RID.UseVisualStyleBackColor = true;
            buttonHelp_RID.Click += buttonHelp_RID_Click;

            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(830, 540);
            Controls.Add(groupBoxCondition_RID);
            Controls.Add(groupBoxOutput_RID);
            Controls.Add(pictureBoxGraph_RID);
            Controls.Add(buttonExecute_RID);
            Controls.Add(buttonHelp_RID);
            Name = "FormMain";
            Text = "Спринт 6 | Задание 6.4 | Вариант 11 | Рогович И.Д.";
            ((System.ComponentModel.ISupportInitialize)pictureBoxGraph_RID).EndInit();
            groupBoxCondition_RID.ResumeLayout(false);
            groupBoxCondition_RID.PerformLayout();
            groupBoxOutput_RID.ResumeLayout(false);
            groupBoxOutput_RID.PerformLayout();
            ResumeLayout(false);
        }

        private Label labelCondition_RID;
        private Label labelResult_RID;
        private TextBox textBoxResult_RID;
        private Button buttonExecute_RID;
        private Button buttonHelp_RID;
        private PictureBox pictureBoxGraph_RID;
        private GroupBox groupBoxCondition_RID;
        private GroupBox groupBoxOutput_RID;
    }
}
