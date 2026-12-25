namespace Tyuiu.KarankevichVI.Sprint6.Task1.V21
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
            textBoxTask_KVI = new TextBox();
            groupBoxInputData_KVI = new GroupBox();
            label = new Label();
            label2 = new Label();
            textBoxStartStep_KVI = new TextBox();
            textBoxStopStep_KVI = new TextBox();
            buttonHelp_KVI = new Button();
            buttonDone_KVI = new Button();
            groupBoxResult_KVI = new GroupBox();
            label1 = new Label();
            textBoxResult_KVI = new TextBox();
            groupBoxTask_KVI.SuspendLayout();
            groupBoxInputData_KVI.SuspendLayout();
            groupBoxResult_KVI.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask_KVI
            // 
            groupBoxTask_KVI.Controls.Add(textBoxTask_KVI);
            groupBoxTask_KVI.Location = new Point(12, 12);
            groupBoxTask_KVI.Name = "groupBoxTask_KVI";
            groupBoxTask_KVI.Size = new Size(493, 289);
            groupBoxTask_KVI.TabIndex = 0;
            groupBoxTask_KVI.TabStop = false;
            groupBoxTask_KVI.Text = "Условие";
            // 
            // textBoxTask_KVI
            // 
            textBoxTask_KVI.Location = new Point(6, 22);
            textBoxTask_KVI.Multiline = true;
            textBoxTask_KVI.Name = "textBoxTask_KVI";
            textBoxTask_KVI.ReadOnly = true;
            textBoxTask_KVI.Size = new Size(481, 95);
            textBoxTask_KVI.TabIndex = 0;
            textBoxTask_KVI.Text = resources.GetString("textBoxTask_KVI.Text");
            // 
            // groupBoxInputData_KVI
            // 
            groupBoxInputData_KVI.Controls.Add(textBoxStopStep_KVI);
            groupBoxInputData_KVI.Controls.Add(textBoxStartStep_KVI);
            groupBoxInputData_KVI.Controls.Add(label2);
            groupBoxInputData_KVI.Controls.Add(label);
            groupBoxInputData_KVI.Location = new Point(12, 307);
            groupBoxInputData_KVI.Name = "groupBoxInputData_KVI";
            groupBoxInputData_KVI.Size = new Size(307, 82);
            groupBoxInputData_KVI.TabIndex = 1;
            groupBoxInputData_KVI.TabStop = false;
            groupBoxInputData_KVI.Text = "Ввод данных";
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(15, 28);
            label.Name = "label";
            label.Size = new Size(69, 15);
            label.TabIndex = 0;
            label.Text = "Старт шага";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(167, 28);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 1;
            label2.Text = "Конец шага";
            // 
            // textBoxStartStep_KVI
            // 
            textBoxStartStep_KVI.Location = new Point(15, 49);
            textBoxStartStep_KVI.Name = "textBoxStartStep_KVI";
            textBoxStartStep_KVI.Size = new Size(100, 23);
            textBoxStartStep_KVI.TabIndex = 2;
            textBoxStartStep_KVI.Text = "-5";
            // 
            // textBoxStopStep_KVI
            // 
            textBoxStopStep_KVI.Location = new Point(167, 49);
            textBoxStopStep_KVI.Name = "textBoxStopStep_KVI";
            textBoxStopStep_KVI.Size = new Size(100, 23);
            textBoxStopStep_KVI.TabIndex = 3;
            textBoxStopStep_KVI.Text = "5";
            // 
            // buttonHelp_KVI
            // 
            buttonHelp_KVI.BackColor = Color.DodgerBlue;
            buttonHelp_KVI.Location = new Point(325, 318);
            buttonHelp_KVI.Name = "buttonHelp_KVI";
            buttonHelp_KVI.Size = new Size(84, 71);
            buttonHelp_KVI.TabIndex = 2;
            buttonHelp_KVI.Text = "Справка";
            buttonHelp_KVI.UseVisualStyleBackColor = false;
            buttonHelp_KVI.Click += this.buttonHelp_KVI_Click;
            // 
            // buttonDone_KVI
            // 
            buttonDone_KVI.BackColor = Color.LimeGreen;
            buttonDone_KVI.Location = new Point(415, 318);
            buttonDone_KVI.Name = "buttonDone_KVI";
            buttonDone_KVI.Size = new Size(84, 71);
            buttonDone_KVI.TabIndex = 3;
            buttonDone_KVI.Text = "Выполнить";
            buttonDone_KVI.UseVisualStyleBackColor = false;
            buttonDone_KVI.Click += this.buttonDone_KVI_Click;
            // 
            // groupBoxResult_KVI
            // 
            groupBoxResult_KVI.Controls.Add(textBoxResult_KVI);
            groupBoxResult_KVI.Controls.Add(label1);
            groupBoxResult_KVI.Location = new Point(511, 12);
            groupBoxResult_KVI.Name = "groupBoxResult_KVI";
            groupBoxResult_KVI.Size = new Size(217, 377);
            groupBoxResult_KVI.TabIndex = 4;
            groupBoxResult_KVI.TabStop = false;
            groupBoxResult_KVI.Text = "Вывод данных";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 22);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 0;
            label1.Text = "Результат:";
            // 
            // textBoxResult_KVI
            // 
            textBoxResult_KVI.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResult_KVI.Location = new Point(9, 43);
            textBoxResult_KVI.Multiline = true;
            textBoxResult_KVI.Name = "textBoxResult_KVI";
            textBoxResult_KVI.ReadOnly = true;
            textBoxResult_KVI.ScrollBars = ScrollBars.Vertical;
            textBoxResult_KVI.Size = new Size(202, 324);
            textBoxResult_KVI.TabIndex = 1;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(744, 401);
            Controls.Add(groupBoxResult_KVI);
            Controls.Add(buttonDone_KVI);
            Controls.Add(buttonHelp_KVI);
            Controls.Add(groupBoxInputData_KVI);
            Controls.Add(groupBoxTask_KVI);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 1 | Вариант 21 | Каранкевич В. И.";
            groupBoxTask_KVI.ResumeLayout(false);
            groupBoxTask_KVI.PerformLayout();
            groupBoxInputData_KVI.ResumeLayout(false);
            groupBoxInputData_KVI.PerformLayout();
            groupBoxResult_KVI.ResumeLayout(false);
            groupBoxResult_KVI.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_KVI;
        private TextBox textBoxTask_KVI;
        private GroupBox groupBoxInputData_KVI;
        private Label label2;
        private Label label;
        private TextBox textBoxStopStep_KVI;
        private TextBox textBoxStartStep_KVI;
        private Button buttonHelp_KVI;
        private Button buttonDone_KVI;
        private GroupBox groupBoxResult_KVI;
        private TextBox textBoxResult_KVI;
        private Label label1;
    }
}
