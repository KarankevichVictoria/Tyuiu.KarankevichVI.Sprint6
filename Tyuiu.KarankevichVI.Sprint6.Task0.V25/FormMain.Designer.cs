namespace Tyuiu.KarankevichVI.Sprint6.Task0.V25
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxTask_KVI = new GroupBox();
            groupBoxInputData_KVI = new GroupBox();
            groupBoxOutputData_KVI = new GroupBox();
            textBoxTask_KVI = new TextBox();
            pictureBoxFormula_KVI = new PictureBox();
            labelVarX_KVI = new Label();
            textBoxVarX_KVI = new TextBox();
            labelResult_KVI = new Label();
            textBoxResult_KVI = new TextBox();
            buttonHelp_KVI = new Button();
            buttonDone_KVI = new Button();
            groupBoxTask_KVI.SuspendLayout();
            groupBoxInputData_KVI.SuspendLayout();
            groupBoxOutputData_KVI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_KVI).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_KVI
            // 
            groupBoxTask_KVI.Controls.Add(pictureBoxFormula_KVI);
            groupBoxTask_KVI.Controls.Add(textBoxTask_KVI);
            groupBoxTask_KVI.Location = new Point(12, 12);
            groupBoxTask_KVI.Name = "groupBoxTask_KVI";
            groupBoxTask_KVI.Size = new Size(453, 115);
            groupBoxTask_KVI.TabIndex = 0;
            groupBoxTask_KVI.TabStop = false;
            groupBoxTask_KVI.Text = "Условие";
            // 
            // groupBoxInputData_KVI
            // 
            groupBoxInputData_KVI.Controls.Add(textBoxVarX_KVI);
            groupBoxInputData_KVI.Controls.Add(labelVarX_KVI);
            groupBoxInputData_KVI.Location = new Point(12, 133);
            groupBoxInputData_KVI.Name = "groupBoxInputData_KVI";
            groupBoxInputData_KVI.Size = new Size(217, 121);
            groupBoxInputData_KVI.TabIndex = 1;
            groupBoxInputData_KVI.TabStop = false;
            groupBoxInputData_KVI.Text = "Ввод данных";
            // 
            // groupBoxOutputData_KVI
            // 
            groupBoxOutputData_KVI.Controls.Add(textBoxResult_KVI);
            groupBoxOutputData_KVI.Controls.Add(labelResult_KVI);
            groupBoxOutputData_KVI.Location = new Point(245, 133);
            groupBoxOutputData_KVI.Name = "groupBoxOutputData_KVI";
            groupBoxOutputData_KVI.Size = new Size(220, 121);
            groupBoxOutputData_KVI.TabIndex = 2;
            groupBoxOutputData_KVI.TabStop = false;
            groupBoxOutputData_KVI.Text = "Вывод данных";
            // 
            // textBoxTask_KVI
            // 
            textBoxTask_KVI.Location = new Point(16, 22);
            textBoxTask_KVI.Multiline = true;
            textBoxTask_KVI.Name = "textBoxTask_KVI";
            textBoxTask_KVI.ReadOnly = true;
            textBoxTask_KVI.Size = new Size(267, 77);
            textBoxTask_KVI.TabIndex = 0;
            textBoxTask_KVI.Text = "Дано выражение вычислить его значение при x = 3, результат вывести в TextBox. Округлить до трёх знаков после запятой.";
            // 
            // pictureBoxFormula_KVI
            // 
            pictureBoxFormula_KVI.Image = (Image)resources.GetObject("pictureBoxFormula_KVI.Image");
            pictureBoxFormula_KVI.Location = new Point(289, 22);
            pictureBoxFormula_KVI.Name = "pictureBoxFormula_KVI";
            pictureBoxFormula_KVI.Size = new Size(147, 77);
            pictureBoxFormula_KVI.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxFormula_KVI.TabIndex = 1;
            pictureBoxFormula_KVI.TabStop = false;
            // 
            // labelVarX_KVI
            // 
            labelVarX_KVI.AutoSize = true;
            labelVarX_KVI.Location = new Point(16, 38);
            labelVarX_KVI.Name = "labelVarX_KVI";
            labelVarX_KVI.Size = new Size(86, 15);
            labelVarX_KVI.TabIndex = 0;
            labelVarX_KVI.Text = "Переменная X";
            // 
            // textBoxVarX_KVI
            // 
            textBoxVarX_KVI.Location = new Point(19, 60);
            textBoxVarX_KVI.Name = "textBoxVarX_KVI";
            textBoxVarX_KVI.Size = new Size(100, 23);
            textBoxVarX_KVI.TabIndex = 1;
            textBoxVarX_KVI.Text = "3";
            textBoxVarX_KVI.KeyPress += this.textBoxVarX_KVI_KeyPress;
            // 
            // labelResult_KVI
            // 
            labelResult_KVI.AutoSize = true;
            labelResult_KVI.Location = new Point(16, 38);
            labelResult_KVI.Name = "labelResult_KVI";
            labelResult_KVI.Size = new Size(60, 15);
            labelResult_KVI.TabIndex = 0;
            labelResult_KVI.Text = "Результат";
            // 
            // textBoxResult_KVI
            // 
            textBoxResult_KVI.Location = new Point(21, 58);
            textBoxResult_KVI.Name = "textBoxResult_KVI";
            textBoxResult_KVI.Size = new Size(100, 23);
            textBoxResult_KVI.TabIndex = 1;
            // 
            // buttonHelp_KVI
            // 
            buttonHelp_KVI.FlatStyle = FlatStyle.Flat;
            buttonHelp_KVI.Location = new Point(245, 260);
            buttonHelp_KVI.Name = "buttonHelp_KVI";
            buttonHelp_KVI.Size = new Size(33, 36);
            buttonHelp_KVI.TabIndex = 3;
            buttonHelp_KVI.Text = "?";
            buttonHelp_KVI.UseVisualStyleBackColor = true;
            buttonHelp_KVI.Click += this.buttonHelp_KVI_Click;
            // 
            // buttonDone_KVI
            // 
            buttonDone_KVI.Location = new Point(284, 260);
            buttonDone_KVI.Name = "buttonDone_KVI";
            buttonDone_KVI.Size = new Size(181, 36);
            buttonDone_KVI.TabIndex = 4;
            buttonDone_KVI.Text = "Выполнить";
            buttonDone_KVI.UseVisualStyleBackColor = true;
            buttonDone_KVI.Click += this.buttonDone_KVI_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(504, 321);
            Controls.Add(buttonDone_KVI);
            Controls.Add(buttonHelp_KVI);
            Controls.Add(groupBoxOutputData_KVI);
            Controls.Add(groupBoxInputData_KVI);
            Controls.Add(groupBoxTask_KVI);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 25 | Каранкевич В. И.";
            groupBoxTask_KVI.ResumeLayout(false);
            groupBoxTask_KVI.PerformLayout();
            groupBoxInputData_KVI.ResumeLayout(false);
            groupBoxInputData_KVI.PerformLayout();
            groupBoxOutputData_KVI.ResumeLayout(false);
            groupBoxOutputData_KVI.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_KVI).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_KVI;
        private GroupBox groupBoxInputData_KVI;
        private GroupBox groupBoxOutputData_KVI;
        private TextBox textBoxTask_KVI;
        private PictureBox pictureBoxFormula_KVI;
        private TextBox textBoxVarX_KVI;
        private Label labelVarX_KVI;
        private Label labelResult_KVI;
        private TextBox textBoxResult_KVI;
        private Button buttonHelp_KVI;
        private Button buttonDone_KVI;
    }
}
