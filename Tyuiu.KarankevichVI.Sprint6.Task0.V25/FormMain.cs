using Tyuiu.KarankevichVI.Sprint6.Task0.V25.Lib;

namespace Tyuiu.KarankevichVI.Sprint6.Task0.V25
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_KVI_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                textBoxResult_KVI.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxVarX_KVI.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxVarX_KVI_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != ',') && (e.KeyChar != 8))
            {
                e.Handled = true;
            }
        }

        private void buttonHelp_KVI_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнила студентка группы ИСПб-26-1 Каранкевич Виктория Игоревна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}