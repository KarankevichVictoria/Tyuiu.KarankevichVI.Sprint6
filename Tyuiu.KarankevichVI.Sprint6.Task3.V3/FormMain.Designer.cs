namespace Tyuiu.KarankevichVI.Sprint6.Task3.V3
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
            dataGridViewMatrix_KVI = new DataGridView();
            textBoxTask_KVI = new TextBox();
            groupBoxResult_KVI = new GroupBox();
            buttonDone_KVI = new Button();
            buttonHelp_KVI = new Button();
            dataGridViewResult_KVI = new DataGridView();
            label1 = new Label();
            groupBoxTask_KVI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_KVI).BeginInit();
            groupBoxResult_KVI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KVI).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_KVI
            // 
            groupBoxTask_KVI.Controls.Add(dataGridViewMatrix_KVI);
            groupBoxTask_KVI.Controls.Add(textBoxTask_KVI);
            groupBoxTask_KVI.Location = new Point(14, 11);
            groupBoxTask_KVI.Name = "groupBoxTask_KVI";
            groupBoxTask_KVI.Size = new Size(446, 278);
            groupBoxTask_KVI.TabIndex = 0;
            groupBoxTask_KVI.TabStop = false;
            groupBoxTask_KVI.Text = "Условие";
            // 
            // dataGridViewMatrix_KVI
            // 
            dataGridViewMatrix_KVI.AllowUserToAddRows = false;
            dataGridViewMatrix_KVI.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix_KVI.ColumnHeadersVisible = false;
            dataGridViewMatrix_KVI.Location = new Point(210, 10);
            dataGridViewMatrix_KVI.Name = "dataGridViewMatrix_KVI";
            dataGridViewMatrix_KVI.ReadOnly = true;
            dataGridViewMatrix_KVI.RowHeadersVisible = false;
            dataGridViewMatrix_KVI.Size = new Size(230, 253);
            dataGridViewMatrix_KVI.TabIndex = 1;
            // 
            // textBoxTask_KVI
            // 
            textBoxTask_KVI.Location = new Point(10, 19);
            textBoxTask_KVI.Multiline = true;
            textBoxTask_KVI.Name = "textBoxTask_KVI";
            textBoxTask_KVI.ReadOnly = true;
            textBoxTask_KVI.Size = new Size(194, 177);
            textBoxTask_KVI.TabIndex = 0;
            textBoxTask_KVI.Text = resources.GetString("textBoxTask_KVI.Text");
            // 
            // groupBoxResult_KVI
            // 
            groupBoxResult_KVI.Controls.Add(buttonDone_KVI);
            groupBoxResult_KVI.Controls.Add(buttonHelp_KVI);
            groupBoxResult_KVI.Controls.Add(dataGridViewResult_KVI);
            groupBoxResult_KVI.Controls.Add(label1);
            groupBoxResult_KVI.Location = new Point(466, 11);
            groupBoxResult_KVI.Name = "groupBoxResult_KVI";
            groupBoxResult_KVI.Size = new Size(186, 278);
            groupBoxResult_KVI.TabIndex = 1;
            groupBoxResult_KVI.TabStop = false;
            groupBoxResult_KVI.Text = "Вывод данных";
            // 
            // buttonDone_KVI
            // 
            buttonDone_KVI.Location = new Point(87, 238);
            buttonDone_KVI.Name = "buttonDone_KVI";
            buttonDone_KVI.Size = new Size(93, 34);
            buttonDone_KVI.TabIndex = 3;
            buttonDone_KVI.Text = "Выполнить";
            buttonDone_KVI.UseVisualStyleBackColor = true;
            buttonDone_KVI.Click += buttonDone_KVI_Click;
            // 
            // buttonHelp_KVI
            // 
            buttonHelp_KVI.Location = new Point(7, 238);
            buttonHelp_KVI.Name = "buttonHelp_KVI";
            buttonHelp_KVI.Size = new Size(36, 34);
            buttonHelp_KVI.TabIndex = 2;
            buttonHelp_KVI.Text = "?";
            buttonHelp_KVI.UseVisualStyleBackColor = true;
            // 
            // dataGridViewResult_KVI
            // 
            dataGridViewResult_KVI.AllowUserToAddRows = false;
            dataGridViewResult_KVI.BackgroundColor = SystemColors.Control;
            dataGridViewResult_KVI.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_KVI.ColumnHeadersVisible = false;
            dataGridViewResult_KVI.Location = new Point(4, 39);
            dataGridViewResult_KVI.Name = "dataGridViewResult_KVI";
            dataGridViewResult_KVI.ReadOnly = true;
            dataGridViewResult_KVI.RowHeadersVisible = false;
            dataGridViewResult_KVI.Size = new Size(171, 193);
            dataGridViewResult_KVI.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 19);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 0;
            label1.Text = "Результат:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(664, 301);
            Controls.Add(groupBoxResult_KVI);
            Controls.Add(groupBoxTask_KVI);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 3 | Вариант 3 | Каранкевич В.И.";
            Load += Form1_Load;
            groupBoxTask_KVI.ResumeLayout(false);
            groupBoxTask_KVI.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_KVI).EndInit();
            groupBoxResult_KVI.ResumeLayout(false);
            groupBoxResult_KVI.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KVI).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_KVI;
        private GroupBox groupBoxResult_KVI;
        private TextBox textBoxTask_KVI;
        private DataGridView dataGridViewMatrix_KVI;
        private Label label1;
        private DataGridView dataGridViewResult_KVI;
        private Button buttonDone_KVI;
        private Button buttonHelp_KVI;
    }
}
