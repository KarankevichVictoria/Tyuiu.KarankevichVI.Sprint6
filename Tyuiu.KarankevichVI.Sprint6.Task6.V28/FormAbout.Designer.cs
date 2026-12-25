namespace Tyuiu.KarankevichVI.Sprint6.Task6.V28
{
    partial class FormAbout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            pictureBoxAvatar_KVI = new PictureBox();
            labelInfo_KVI = new Label();
            buttonOk_KVI = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar_KVI).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxAvatar_KVI
            // 
            pictureBoxAvatar_KVI.Image = (Image)resources.GetObject("pictureBoxAvatar_KVI.Image");
            pictureBoxAvatar_KVI.Location = new Point(12, 51);
            pictureBoxAvatar_KVI.Name = "pictureBoxAvatar_KVI";
            pictureBoxAvatar_KVI.Size = new Size(330, 345);
            pictureBoxAvatar_KVI.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxAvatar_KVI.TabIndex = 0;
            pictureBoxAvatar_KVI.TabStop = false;
            // 
            // labelInfo_KVI
            // 
            labelInfo_KVI.AutoSize = true;
            labelInfo_KVI.Location = new Point(46, 414);
            labelInfo_KVI.Name = "labelInfo_KVI";
            labelInfo_KVI.Size = new Size(680, 15);
            labelInfo_KVI.TabIndex = 1;
            labelInfo_KVI.Text = "Программа разработана в рамках изучения C# | Тюменский индустриальный университет | Каранкевич В. И. | ИСПб-26-1";
            // 
            // buttonOk_KVI
            // 
            buttonOk_KVI.Location = new Point(647, 340);
            buttonOk_KVI.Name = "buttonOk_KVI";
            buttonOk_KVI.Size = new Size(103, 46);
            buttonOk_KVI.TabIndex = 2;
            buttonOk_KVI.Text = "OK";
            buttonOk_KVI.UseVisualStyleBackColor = true;
            buttonOk_KVI.Click += buttonOk_KVI_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonOk_KVI);
            Controls.Add(labelInfo_KVI);
            Controls.Add(pictureBoxAvatar_KVI);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar_KVI).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxAvatar_KVI;
        private Label labelInfo_KVI;
        private Button buttonOk_KVI;
    }
}