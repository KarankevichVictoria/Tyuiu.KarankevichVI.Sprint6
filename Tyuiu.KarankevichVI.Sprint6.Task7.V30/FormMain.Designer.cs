namespace Tyuiu.KarankevichVI.Sprint6.Task7.V30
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
            buttonOpenFile_KVI = new Button();
            buttonDone_KVI = new Button();
            buttonSaveFile_KVI = new Button();
            buttonHelp_KVI = new Button();
            groupBoxTask_KVI = new GroupBox();
            textBoxTask_KVI = new TextBox();
            groupBoxIn_KVI = new GroupBox();
            groupBoxOut_KVI = new GroupBox();
            dataGridViewInMatrix_KVI = new DataGridView();
            dataGridViewOutMatrix_KVI = new DataGridView();
            openFileDialogTask_KVI = new OpenFileDialog();
            saveFileDialogMatrix_KVI = new SaveFileDialog();
            groupBoxTask_KVI.SuspendLayout();
            groupBoxIn_KVI.SuspendLayout();
            groupBoxOut_KVI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInMatrix_KVI).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutMatrix_KVI).BeginInit();
            SuspendLayout();
            // 
            // buttonOpenFile_KVI
            // 
            buttonOpenFile_KVI.Cursor = Cursors.Hand;
            buttonOpenFile_KVI.FlatStyle = FlatStyle.Flat;
            buttonOpenFile_KVI.Location = new Point(12, 10);
            buttonOpenFile_KVI.Name = "buttonOpenFile_KVI";
            buttonOpenFile_KVI.Size = new Size(87, 62);
            buttonOpenFile_KVI.TabIndex = 0;
            buttonOpenFile_KVI.Text = "Открыть";
            buttonOpenFile_KVI.UseVisualStyleBackColor = true;
            buttonOpenFile_KVI.Click += this.buttonOpenFile_KVI_Click;
            // 
            // buttonDone_KVI
            // 
            buttonDone_KVI.Cursor = Cursors.Hand;
            buttonDone_KVI.Enabled = false;
            buttonDone_KVI.FlatStyle = FlatStyle.Flat;
            buttonDone_KVI.Location = new Point(134, 10);
            buttonDone_KVI.Name = "buttonDone_KVI";
            buttonDone_KVI.Size = new Size(80, 62);
            buttonDone_KVI.TabIndex = 1;
            buttonDone_KVI.Text = "Выполнить";
            buttonDone_KVI.UseVisualStyleBackColor = true;
            buttonDone_KVI.Click += this.buttonDone_KVI_Click;
            // 
            // buttonSaveFile_KVI
            // 
            buttonSaveFile_KVI.Cursor = Cursors.Hand;
            buttonSaveFile_KVI.Enabled = false;
            buttonSaveFile_KVI.FlatStyle = FlatStyle.Flat;
            buttonSaveFile_KVI.Location = new Point(254, 12);
            buttonSaveFile_KVI.Name = "buttonSaveFile_KVI";
            buttonSaveFile_KVI.Size = new Size(82, 60);
            buttonSaveFile_KVI.TabIndex = 2;
            buttonSaveFile_KVI.Text = "Сохранить";
            buttonSaveFile_KVI.UseVisualStyleBackColor = true;
            buttonSaveFile_KVI.Click += this.buttonSaveFile_KVI_Click;
            // 
            // buttonHelp_KVI
            // 
            buttonHelp_KVI.Cursor = Cursors.Hand;
            buttonHelp_KVI.FlatStyle = FlatStyle.Flat;
            buttonHelp_KVI.Location = new Point(877, 12);
            buttonHelp_KVI.Name = "buttonHelp_KVI";
            buttonHelp_KVI.Size = new Size(75, 62);
            buttonHelp_KVI.TabIndex = 3;
            buttonHelp_KVI.Text = "?";
            buttonHelp_KVI.UseVisualStyleBackColor = true;
            buttonHelp_KVI.Click += this.buttonHelp_KVI_Click;
            // 
            // groupBoxTask_KVI
            // 
            groupBoxTask_KVI.Controls.Add(textBoxTask_KVI);
            groupBoxTask_KVI.Location = new Point(12, 78);
            groupBoxTask_KVI.Name = "groupBoxTask_KVI";
            groupBoxTask_KVI.Size = new Size(940, 100);
            groupBoxTask_KVI.TabIndex = 4;
            groupBoxTask_KVI.TabStop = false;
            groupBoxTask_KVI.Text = "Условие";
            // 
            // textBoxTask_KVI
            // 
            textBoxTask_KVI.Location = new Point(10, 23);
            textBoxTask_KVI.Multiline = true;
            textBoxTask_KVI.Name = "textBoxTask_KVI";
            textBoxTask_KVI.ReadOnly = true;
            textBoxTask_KVI.Size = new Size(912, 61);
            textBoxTask_KVI.TabIndex = 0;
            textBoxTask_KVI.Text = resources.GetString("textBoxTask_KVI.Text");
            // 
            // groupBoxIn_KVI
            // 
            groupBoxIn_KVI.Controls.Add(dataGridViewInMatrix_KVI);
            groupBoxIn_KVI.Location = new Point(12, 197);
            groupBoxIn_KVI.Name = "groupBoxIn_KVI";
            groupBoxIn_KVI.Size = new Size(456, 292);
            groupBoxIn_KVI.TabIndex = 5;
            groupBoxIn_KVI.TabStop = false;
            groupBoxIn_KVI.Text = "Ввод";
            // 
            // groupBoxOut_KVI
            // 
            groupBoxOut_KVI.Controls.Add(dataGridViewOutMatrix_KVI);
            groupBoxOut_KVI.Location = new Point(486, 197);
            groupBoxOut_KVI.Name = "groupBoxOut_KVI";
            groupBoxOut_KVI.Size = new Size(466, 292);
            groupBoxOut_KVI.TabIndex = 6;
            groupBoxOut_KVI.TabStop = false;
            groupBoxOut_KVI.Text = "Вывод";
            // 
            // dataGridViewInMatrix_KVI
            // 
            dataGridViewInMatrix_KVI.AllowUserToAddRows = false;
            dataGridViewInMatrix_KVI.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInMatrix_KVI.ColumnHeadersVisible = false;
            dataGridViewInMatrix_KVI.Location = new Point(6, 22);
            dataGridViewInMatrix_KVI.Name = "dataGridViewInMatrix_KVI";
            dataGridViewInMatrix_KVI.ReadOnly = true;
            dataGridViewInMatrix_KVI.RowHeadersVisible = false;
            dataGridViewInMatrix_KVI.Size = new Size(444, 264);
            dataGridViewInMatrix_KVI.TabIndex = 0;
            // 
            // dataGridViewOutMatrix_KVI
            // 
            dataGridViewOutMatrix_KVI.AllowUserToAddRows = false;
            dataGridViewOutMatrix_KVI.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOutMatrix_KVI.ColumnHeadersVisible = false;
            dataGridViewOutMatrix_KVI.Location = new Point(12, 22);
            dataGridViewOutMatrix_KVI.Name = "dataGridViewOutMatrix_KVI";
            dataGridViewOutMatrix_KVI.ReadOnly = true;
            dataGridViewOutMatrix_KVI.RowHeadersVisible = false;
            dataGridViewOutMatrix_KVI.Size = new Size(448, 264);
            dataGridViewOutMatrix_KVI.TabIndex = 0;
            // 
            // openFileDialogTask_KVI
            // 
            openFileDialogTask_KVI.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 501);
            Controls.Add(groupBoxOut_KVI);
            Controls.Add(groupBoxIn_KVI);
            Controls.Add(groupBoxTask_KVI);
            Controls.Add(buttonHelp_KVI);
            Controls.Add(buttonSaveFile_KVI);
            Controls.Add(buttonDone_KVI);
            Controls.Add(buttonOpenFile_KVI);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 7 | Вариант 30 | Каранкевич В.И.";
            Load += this.FormMain_Load;
            groupBoxTask_KVI.ResumeLayout(false);
            groupBoxTask_KVI.PerformLayout();
            groupBoxIn_KVI.ResumeLayout(false);
            groupBoxOut_KVI.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewInMatrix_KVI).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutMatrix_KVI).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonOpenFile_KVI;
        private Button buttonDone_KVI;
        private Button buttonSaveFile_KVI;
        private Button buttonHelp_KVI;
        private GroupBox groupBoxTask_KVI;
        private TextBox textBoxTask_KVI;
        private GroupBox groupBoxIn_KVI;
        private DataGridView dataGridViewInMatrix_KVI;
        private GroupBox groupBoxOut_KVI;
        private DataGridView dataGridViewOutMatrix_KVI;
        private OpenFileDialog openFileDialogTask_KVI;
        private SaveFileDialog saveFileDialogMatrix_KVI;
    }
}
