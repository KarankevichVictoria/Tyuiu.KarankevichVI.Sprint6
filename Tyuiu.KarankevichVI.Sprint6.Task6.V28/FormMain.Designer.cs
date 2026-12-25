namespace Tyuiu.KarankevichVI.Sprint6.Task6.V28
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
            buttonOpenFile_KVI = new Button();
            buttonDone_KVI = new Button();
            buttonHelp_KVI = new Button();
            groupBoxIn_KVI = new GroupBox();
            groupBoxOut_KVI = new GroupBox();
            textBoxIn_KVI = new TextBox();
            textBoxOut_KVI = new TextBox();
            openFileDialogTask_KVI = new OpenFileDialog();
            groupBoxTask_KVI.SuspendLayout();
            groupBoxIn_KVI.SuspendLayout();
            groupBoxOut_KVI.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask_KVI
            // 
            groupBoxTask_KVI.Controls.Add(buttonHelp_KVI);
            groupBoxTask_KVI.Controls.Add(buttonDone_KVI);
            groupBoxTask_KVI.Controls.Add(buttonOpenFile_KVI);
            groupBoxTask_KVI.Controls.Add(textBoxTask_KVI);
            groupBoxTask_KVI.Location = new Point(12, 12);
            groupBoxTask_KVI.Name = "groupBoxTask_KVI";
            groupBoxTask_KVI.Size = new Size(810, 97);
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
            textBoxTask_KVI.Size = new Size(559, 69);
            textBoxTask_KVI.TabIndex = 0;
            textBoxTask_KVI.Text = resources.GetString("textBoxTask_KVI.Text");
            // 
            // buttonOpenFile_KVI
            // 
            buttonOpenFile_KVI.Cursor = Cursors.Hand;
            buttonOpenFile_KVI.Location = new Point(571, 22);
            buttonOpenFile_KVI.Name = "buttonOpenFile_KVI";
            buttonOpenFile_KVI.Size = new Size(75, 23);
            buttonOpenFile_KVI.TabIndex = 1;
            buttonOpenFile_KVI.Text = "Открыть";
            buttonOpenFile_KVI.UseVisualStyleBackColor = true;
            buttonOpenFile_KVI.Click += this.buttonOpenFile_KVI_Click;
            // 
            // buttonDone_KVI
            // 
            buttonDone_KVI.Cursor = Cursors.Hand;
            buttonDone_KVI.Enabled = false;
            buttonDone_KVI.Location = new Point(663, 22);
            buttonDone_KVI.Name = "buttonDone_KVI";
            buttonDone_KVI.Size = new Size(92, 23);
            buttonDone_KVI.TabIndex = 2;
            buttonDone_KVI.Text = "Выполнить";
            buttonDone_KVI.UseVisualStyleBackColor = true;
            buttonDone_KVI.Click += this.buttonDone_KVI_Click;
            // 
            // buttonHelp_KVI
            // 
            buttonHelp_KVI.Cursor = Cursors.Hand;
            buttonHelp_KVI.Location = new Point(775, 22);
            buttonHelp_KVI.Name = "buttonHelp_KVI";
            buttonHelp_KVI.Size = new Size(29, 23);
            buttonHelp_KVI.TabIndex = 3;
            buttonHelp_KVI.Text = "?";
            buttonHelp_KVI.UseVisualStyleBackColor = true;
            buttonHelp_KVI.Click += this.buttonHelp_KVI_Click;
            // 
            // groupBoxIn_KVI
            // 
            groupBoxIn_KVI.Controls.Add(textBoxIn_KVI);
            groupBoxIn_KVI.Location = new Point(28, 134);
            groupBoxIn_KVI.Name = "groupBoxIn_KVI";
            groupBoxIn_KVI.Size = new Size(320, 290);
            groupBoxIn_KVI.TabIndex = 1;
            groupBoxIn_KVI.TabStop = false;
            groupBoxIn_KVI.Text = "Ввод";
            // 
            // groupBoxOut_KVI
            // 
            groupBoxOut_KVI.Controls.Add(textBoxOut_KVI);
            groupBoxOut_KVI.Location = new Point(441, 134);
            groupBoxOut_KVI.Name = "groupBoxOut_KVI";
            groupBoxOut_KVI.Size = new Size(337, 290);
            groupBoxOut_KVI.TabIndex = 2;
            groupBoxOut_KVI.TabStop = false;
            groupBoxOut_KVI.Text = "Вывод";
            // 
            // textBoxIn_KVI
            // 
            textBoxIn_KVI.Location = new Point(6, 22);
            textBoxIn_KVI.Multiline = true;
            textBoxIn_KVI.Name = "textBoxIn_KVI";
            textBoxIn_KVI.ReadOnly = true;
            textBoxIn_KVI.ScrollBars = ScrollBars.Vertical;
            textBoxIn_KVI.Size = new Size(308, 262);
            textBoxIn_KVI.TabIndex = 0;
            // 
            // textBoxOut_KVI
            // 
            textBoxOut_KVI.Location = new Point(6, 22);
            textBoxOut_KVI.Multiline = true;
            textBoxOut_KVI.Name = "textBoxOut_KVI";
            textBoxOut_KVI.ReadOnly = true;
            textBoxOut_KVI.ScrollBars = ScrollBars.Vertical;
            textBoxOut_KVI.Size = new Size(320, 262);
            textBoxOut_KVI.TabIndex = 0;
            // 
            // openFileDialogTask_KVI
            // 
            openFileDialogTask_KVI.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(834, 441);
            Controls.Add(groupBoxOut_KVI);
            Controls.Add(groupBoxIn_KVI);
            Controls.Add(groupBoxTask_KVI);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 6 | Вариант 28 | Каранкевич В.И.";
            groupBoxTask_KVI.ResumeLayout(false);
            groupBoxTask_KVI.PerformLayout();
            groupBoxIn_KVI.ResumeLayout(false);
            groupBoxIn_KVI.PerformLayout();
            groupBoxOut_KVI.ResumeLayout(false);
            groupBoxOut_KVI.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_KVI;
        private TextBox textBoxTask_KVI;
        private Button buttonHelp_KVI;
        private Button buttonDone_KVI;
        private Button buttonOpenFile_KVI;
        private GroupBox groupBoxIn_KVI;
        private GroupBox groupBoxOut_KVI;
        private TextBox textBoxIn_KVI;
        private TextBox textBoxOut_KVI;
        private OpenFileDialog openFileDialogTask_KVI;
    }
}
