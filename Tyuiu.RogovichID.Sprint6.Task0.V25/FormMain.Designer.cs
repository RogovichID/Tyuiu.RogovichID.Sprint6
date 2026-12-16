
namespace Tyuiu.RogovichID.Sprint6.Task0.V25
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            pictureBoxFormula_RID = new PictureBox();
            textBoxVarX_RID = new TextBox();
            labelX_RID = new Label();
            textBoxResultOutPut_RID = new TextBox();
            buttonHelp_RID = new Button();
            buttonCalculate_RID = new Button();
            groupBoxZadanie_RID = new GroupBox();
            labelYslovie_RID = new Label();
            groupBoxIn_RID = new GroupBox();
            groupBoxOut_RID = new GroupBox();
            labelRes_RID = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_RID).BeginInit();
            groupBoxZadanie_RID.SuspendLayout();
            groupBoxIn_RID.SuspendLayout();
            groupBoxOut_RID.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBoxFormula_RID
            // 
            pictureBoxFormula_RID.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxFormula_RID.ErrorImage = null;
            pictureBoxFormula_RID.Image = (Image)resources.GetObject("pictureBoxFormula_RID.Image");
            pictureBoxFormula_RID.Location = new Point(584, 37);
            pictureBoxFormula_RID.Margin = new Padding(2);
            pictureBoxFormula_RID.Name = "pictureBoxFormula_RID";
            pictureBoxFormula_RID.Size = new Size(156, 80);
            pictureBoxFormula_RID.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxFormula_RID.TabIndex = 1;
            pictureBoxFormula_RID.TabStop = false;
            // 
            // textBoxVarX_RID
            // 
            textBoxVarX_RID.AcceptsReturn = true;
            textBoxVarX_RID.BackColor = SystemColors.HighlightText;
            textBoxVarX_RID.BorderStyle = BorderStyle.FixedSingle;
            textBoxVarX_RID.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxVarX_RID.Location = new Point(5, 86);
            textBoxVarX_RID.Margin = new Padding(2);
            textBoxVarX_RID.Name = "textBoxVarX_RID";
            textBoxVarX_RID.Size = new Size(124, 30);
            textBoxVarX_RID.TabIndex = 3;
            textBoxVarX_RID.KeyPress += textBoxVarX_KeyPress;
            // 
            // labelX_RID
            // 
            labelX_RID.AutoSize = true;
            labelX_RID.Font = new Font("Times New Roman", 10F);
            labelX_RID.Location = new Point(15, 56);
            labelX_RID.Margin = new Padding(2, 0, 2, 0);
            labelX_RID.Name = "labelX_RID";
            labelX_RID.Size = new Size(98, 19);
            labelX_RID.TabIndex = 6;
            labelX_RID.Text = "Параметр X:";
            // 
            // textBoxResultOutPut_RID
            // 
            textBoxResultOutPut_RID.AcceptsReturn = true;
            textBoxResultOutPut_RID.BackColor = SystemColors.HighlightText;
            textBoxResultOutPut_RID.BorderStyle = BorderStyle.FixedSingle;
            textBoxResultOutPut_RID.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResultOutPut_RID.Location = new Point(7, 86);
            textBoxResultOutPut_RID.Margin = new Padding(2);
            textBoxResultOutPut_RID.Name = "textBoxResultOutPut_RID";
            textBoxResultOutPut_RID.ReadOnly = true;
            textBoxResultOutPut_RID.Size = new Size(232, 30);
            textBoxResultOutPut_RID.TabIndex = 8;
            // 
            // buttonHelp_RID
            // 
            buttonHelp_RID.Font = new Font("Times New Roman", 15F);
            buttonHelp_RID.Location = new Point(499, 445);
            buttonHelp_RID.Margin = new Padding(2);
            buttonHelp_RID.Name = "buttonHelp_RID";
            buttonHelp_RID.Size = new Size(57, 55);
            buttonHelp_RID.TabIndex = 9;
            buttonHelp_RID.Text = "?";
            buttonHelp_RID.UseVisualStyleBackColor = true;
            buttonHelp_RID.Click += buttonHelp_Click;
            // 
            // buttonCalculate_RID
            // 
            buttonCalculate_RID.Font = new Font("Times New Roman", 12F);
            buttonCalculate_RID.Location = new Point(582, 445);
            buttonCalculate_RID.Margin = new Padding(2);
            buttonCalculate_RID.Name = "buttonCalculate_RID";
            buttonCalculate_RID.Size = new Size(156, 55);
            buttonCalculate_RID.TabIndex = 10;
            buttonCalculate_RID.Text = "Выполнить";
            buttonCalculate_RID.UseVisualStyleBackColor = true;
            buttonCalculate_RID.Click += buttonCalculate_RID_Click;
            // 
            // groupBoxZadanie_RID
            // 
            groupBoxZadanie_RID.Controls.Add(labelYslovie_RID);
            groupBoxZadanie_RID.Location = new Point(7, 12);
            groupBoxZadanie_RID.Name = "groupBoxZadanie_RID";
            groupBoxZadanie_RID.Size = new Size(758, 228);
            groupBoxZadanie_RID.TabIndex = 11;
            groupBoxZadanie_RID.TabStop = false;
            groupBoxZadanie_RID.Text = "Условие";
            // 
            // labelYslovie_RID
            // 
            labelYslovie_RID.AutoSize = true;
            labelYslovie_RID.Location = new Point(15, 37);
            labelYslovie_RID.Name = "labelYslovie_RID";
            labelYslovie_RID.Size = new Size(239, 20);
            labelYslovie_RID.TabIndex = 7;
            labelYslovie_RID.Text = "Вычислить значение выражения\r\n";
            // 
            // groupBoxIn_RID
            // 
            groupBoxIn_RID.Controls.Add(labelX_RID);
            groupBoxIn_RID.Controls.Add(textBoxVarX_RID);
            groupBoxIn_RID.Location = new Point(7, 262);
            groupBoxIn_RID.Name = "groupBoxIn_RID";
            groupBoxIn_RID.Size = new Size(475, 152);
            groupBoxIn_RID.TabIndex = 1;
            groupBoxIn_RID.TabStop = false;
            groupBoxIn_RID.Text = "Ввод данных";
            // 
            // groupBoxOut_RID
            // 
            groupBoxOut_RID.Controls.Add(labelRes_RID);
            groupBoxOut_RID.Controls.Add(textBoxResultOutPut_RID);
            groupBoxOut_RID.Location = new Point(499, 262);
            groupBoxOut_RID.Name = "groupBoxOut_RID";
            groupBoxOut_RID.Size = new Size(266, 152);
            groupBoxOut_RID.TabIndex = 1;
            groupBoxOut_RID.TabStop = false;
            groupBoxOut_RID.Text = "Вывод данных";
            // 
            // labelRes_RID
            // 
            labelRes_RID.AutoSize = true;
            labelRes_RID.Font = new Font("Segoe UI", 10F);
            labelRes_RID.Location = new Point(7, 50);
            labelRes_RID.Name = "labelRes_RID";
            labelRes_RID.Size = new Size(90, 23);
            labelRes_RID.TabIndex = 8;
            labelRes_RID.Text = "Результат:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(771, 527);
            Controls.Add(pictureBoxFormula_RID);
            Controls.Add(groupBoxZadanie_RID);
            Controls.Add(buttonCalculate_RID);
            Controls.Add(buttonHelp_RID);
            Controls.Add(groupBoxIn_RID);
            Controls.Add(groupBoxOut_RID);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 25 | Рогович И.Д.";
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_RID).EndInit();
            groupBoxZadanie_RID.ResumeLayout(false);
            groupBoxZadanie_RID.PerformLayout();
            groupBoxIn_RID.ResumeLayout(false);
            groupBoxIn_RID.PerformLayout();
            groupBoxOut_RID.ResumeLayout(false);
            groupBoxOut_RID.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBoxFormula_RID;
        private TextBox textBoxVarX_RID;
        private Label labelX_RID;
        private TextBox textBoxResultOutPut_RID;
        private Button buttonHelp_RID;
        private Button buttonCalculate_RID;
        private GroupBox groupBoxZadanie_RID;
        private GroupBox groupBoxIn_RID;
        private GroupBox groupBoxOut_RID;
        private Label labelYslovie_RID;
        private Label labelRes_RID;
    }
}
