using Tyuiu.KarankevichVI.Sprint6.Task1.V21.Lib;

namespace Tyuiu.KarankevichVI.Sprint6.Task1.V21
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        private void buttonDone_KVI_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_KVI.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_KVI.Text);

                string strLine;

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxResult_KVI.Text = "";
                textBoxResult_KVI.AppendText("+----------+----------+" + Environment.NewLine);
                textBoxResult_KVI.AppendText("|    X     |   f(x)   |" + Environment.NewLine);
                textBoxResult_KVI.AppendText("+----------+----------+" + Environment.NewLine);

                for (int i = 0; i <= len - 1; i++)
                {
                    strLine = String.Format("|{0,5:d}     |  {1, 6:f2}  |", startStep, valueArray[i]);
                    textBoxResult_KVI.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }

                textBoxResult_KVI.AppendText("+----------+----------+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KVI_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнила студентка группы ИСПб-26-1 Каранкевич Виктория Игоревна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}