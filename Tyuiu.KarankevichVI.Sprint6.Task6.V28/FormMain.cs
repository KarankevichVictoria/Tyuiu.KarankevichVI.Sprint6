using System.IO;
using Tyuiu.KarankevichVI.Sprint6.Task6.V28.Lib;

namespace Tyuiu.KarankevichVI.Sprint6.Task6.V28
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        string openFilePath;
        DataService ds = new DataService();

        private void buttonOpenFile_KVI_Click(object sender, EventArgs e)
        {
            openFileDialogTask_KVI.ShowDialog();
            openFilePath = openFileDialogTask_KVI.FileName;
            if (!string.IsNullOrEmpty(openFilePath))
            {
                textBoxIn_KVI.Text = File.ReadAllText(openFilePath);
                groupBoxOut_KVI.Text = groupBoxOut_KVI.Text + " " + openFileDialogTask_KVI.FileName;
                buttonDone_KVI.Enabled = true;
            }
        }

        private void buttonDone_KVI_Click(object sender, EventArgs e)
        {
            textBoxOut_KVI.Text = ds.CollectTextFromFile(openFilePath);
        }

        private void buttonHelp_KVI_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}