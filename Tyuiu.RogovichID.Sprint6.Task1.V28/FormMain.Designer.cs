
namespace Tyuiu.RogovichID.Sprint6.Task1.V28
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox groupBoxCondition_RID;
        private System.Windows.Forms.Label labelCondition_RID;

        private System.Windows.Forms.GroupBox groupBoxInput_RID;
        private System.Windows.Forms.Label labelStartValue_RID;
        private System.Windows.Forms.TextBox textBoxStartValue_RID;
        private System.Windows.Forms.Label labelStopValue_RID;
        private System.Windows.Forms.TextBox textBoxStopValue_RID;

        private System.Windows.Forms.GroupBox groupBoxOutput_RID;
        private System.Windows.Forms.Label labelResult_RID;
        private System.Windows.Forms.TextBox textBoxResult_RID;

        private System.Windows.Forms.Button buttonExecute_RID;
        private System.Windows.Forms.Button buttonHelp_RID;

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
            groupBoxCondition_RID = new System.Windows.Forms.GroupBox();
            labelCondition_RID = new System.Windows.Forms.Label();

            groupBoxInput_RID = new System.Windows.Forms.GroupBox();
            labelStartValue_RID = new System.Windows.Forms.Label();
            textBoxStartValue_RID = new System.Windows.Forms.TextBox();
            labelStopValue_RID = new System.Windows.Forms.Label();
            textBoxStopValue_RID = new System.Windows.Forms.TextBox();

            groupBoxOutput_RID = new System.Windows.Forms.GroupBox();
            labelResult_RID = new System.Windows.Forms.Label();
            textBoxResult_RID = new System.Windows.Forms.TextBox();

            buttonExecute_RID = new System.Windows.Forms.Button();
            buttonHelp_RID = new System.Windows.Forms.Button();

            groupBoxCondition_RID.SuspendLayout();
            groupBoxInput_RID.SuspendLayout();
            groupBoxOutput_RID.SuspendLayout();
            SuspendLayout();

            // groupBoxCondition_RID
            groupBoxCondition_RID.Controls.Add(labelCondition_RID);
            groupBoxCondition_RID.Location = new System.Drawing.Point(12, 12);
            groupBoxCondition_RID.Name = "groupBoxCondition_RID";
            groupBoxCondition_RID.Size = new System.Drawing.Size(660, 150);
            groupBoxCondition_RID.TabIndex = 0;
            groupBoxCondition_RID.TabStop = false;
            groupBoxCondition_RID.Text = "Условие";

            // labelCondition_RID
            labelCondition_RID.Location = new System.Drawing.Point(15, 25);
            labelCondition_RID.Name = "labelCondition_RID";
            labelCondition_RID.Size = new System.Drawing.Size(630, 110);
            labelCondition_RID.TabIndex = 0;
            labelCondition_RID.Text =
                "Вычислить значения функции F(x) = cos(x) + 4x/2 - sin(x) * 3x " +
                "на диапазоне [-5; 5] с шагом 1. " +
                "Проверить деление на ноль. " +
                "При делении на ноль вернуть 0. " +
                "Результат округлить до двух знаков после запятой.";

            // groupBoxInput_RID
            groupBoxInput_RID.Controls.Add(labelStartValue_RID);
            groupBoxInput_RID.Controls.Add(textBoxStartValue_RID);
            groupBoxInput_RID.Controls.Add(labelStopValue_RID);
            groupBoxInput_RID.Controls.Add(textBoxStopValue_RID);
            groupBoxInput_RID.Location = new System.Drawing.Point(12, 175);
            groupBoxInput_RID.Name = "groupBoxInput_RID";
            groupBoxInput_RID.Size = new System.Drawing.Size(360, 125);
            groupBoxInput_RID.TabIndex = 1;
            groupBoxInput_RID.TabStop = false;
            groupBoxInput_RID.Text = "Ввод данных";

            // labelStartValue_RID
            labelStartValue_RID.AutoSize = true;
            labelStartValue_RID.Location = new System.Drawing.Point(15, 30);
            labelStartValue_RID.Name = "labelStartValue_RID";
            labelStartValue_RID.Size = new System.Drawing.Size(110, 20);
            labelStartValue_RID.TabIndex = 0;
            labelStartValue_RID.Text = "Начало диапазона:";

            // textBoxStartValue_RID
            textBoxStartValue_RID.Location = new System.Drawing.Point(18, 60);
            textBoxStartValue_RID.Name = "textBoxStartValue_RID";
            textBoxStartValue_RID.Size = new System.Drawing.Size(120, 27);
            textBoxStartValue_RID.TabIndex = 1;
            textBoxStartValue_RID.Text = "-5";

            // labelStopValue_RID
            labelStopValue_RID.AutoSize = true;
            labelStopValue_RID.Location = new System.Drawing.Point(175, 30);
            labelStopValue_RID.Name = "labelStopValue_RID";
            labelStopValue_RID.Size = new System.Drawing.Size(115, 20);
            labelStopValue_RID.TabIndex = 2;
            labelStopValue_RID.Text = "Конец диапазона:";

            // textBoxStopValue_RID
            textBoxStopValue_RID.Location = new System.Drawing.Point(178, 60);
            textBoxStopValue_RID.Name = "textBoxStopValue_RID";
            textBoxStopValue_RID.Size = new System.Drawing.Size(120, 27);
            textBoxStopValue_RID.TabIndex = 3;
            textBoxStopValue_RID.Text = "5";

            // groupBoxOutput_RID
            groupBoxOutput_RID.Controls.Add(labelResult_RID);
            groupBoxOutput_RID.Controls.Add(textBoxResult_RID);
            groupBoxOutput_RID.Location = new System.Drawing.Point(390, 175);
            groupBoxOutput_RID.Name = "groupBoxOutput_RID";
            groupBoxOutput_RID.Size = new System.Drawing.Size(282, 275);
            groupBoxOutput_RID.TabIndex = 2;
            groupBoxOutput_RID.TabStop = false;
            groupBoxOutput_RID.Text = "Вывод данных";

            // labelResult_RID
            labelResult_RID.AutoSize = true;
            labelResult_RID.Location = new System.Drawing.Point(15, 25);
            labelResult_RID.Name = "labelResult_RID";
            labelResult_RID.Size = new System.Drawing.Size(66, 20);
            labelResult_RID.TabIndex = 0;
            labelResult_RID.Text = "Результат:";

            // textBoxResult_RID
            textBoxResult_RID.Location = new System.Drawing.Point(18, 55);
            textBoxResult_RID.Multiline = true;
            textBoxResult_RID.Name = "textBoxResult_RID";
            textBoxResult_RID.ReadOnly = true;
            textBoxResult_RID.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            textBoxResult_RID.Size = new System.Drawing.Size(245, 200);
            textBoxResult_RID.TabIndex = 1;

            // buttonExecute_RID
            buttonExecute_RID.Location = new System.Drawing.Point(390, 465);
            buttonExecute_RID.Name = "buttonExecute_RID";
            buttonExecute_RID.Size = new System.Drawing.Size(160, 40);
            buttonExecute_RID.TabIndex = 3;
            buttonExecute_RID.Text = "Выполнить";
            buttonExecute_RID.UseVisualStyleBackColor = true;
            buttonExecute_RID.Click += buttonExecute_RID_Click;

            // buttonHelp_RID
            buttonHelp_RID.Location = new System.Drawing.Point(570, 465);
            buttonHelp_RID.Name = "buttonHelp_RID";
            buttonHelp_RID.Size = new System.Drawing.Size(102, 40);
            buttonHelp_RID.TabIndex = 4;
            buttonHelp_RID.Text = "?";
            buttonHelp_RID.UseVisualStyleBackColor = true;
            buttonHelp_RID.Click += buttonHelp_RID_Click;

            // FormMain
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(684, 525);
            Controls.Add(groupBoxCondition_RID);
            Controls.Add(groupBoxInput_RID);
            Controls.Add(groupBoxOutput_RID);
            Controls.Add(buttonExecute_RID);
            Controls.Add(buttonHelp_RID);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Task 1 | Вариант 28 | Рогович И.Д.";

            groupBoxCondition_RID.ResumeLayout(false);
            groupBoxInput_RID.ResumeLayout(false);
            groupBoxInput_RID.PerformLayout();
            groupBoxOutput_RID.ResumeLayout(false);
            groupBoxOutput_RID.PerformLayout();
            ResumeLayout(false);
        }
    }
}
