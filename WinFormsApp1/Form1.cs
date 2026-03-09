namespace WinFormsApp1
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Number.Text = Properties.Settings.Default.Number.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int Num;
            try
            {
                Num = int.Parse(this.Number.Text);
            }
            catch(FormatException) {
                MessageBox.Show("Некорректный ввод", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Properties.Settings.Default.Number = Num;
            Properties.Settings.Default.Save();


            MessageBox.Show(Logic.FindMaxDigit(Num));
        }
    }

    public class Logic
    {
        public static string FindMaxDigit(int numb)
        {
            string outMessage = "";
            int first = numb / 100;
            int second = (numb - 100 * first) / 10;
            int third = numb - (first * 100 + second * 10);
            if (first >= second && first >= third)
            {
                outMessage = $"Наибольшее {first}";
            }
            else if (second >= first && second >= third)
            {
                outMessage = $"Наибольшее {second}";
            }
            else if (third >= first && third >= second)
            {
                outMessage = $"Наибольшее {third}";
            }
            return outMessage;
        }
    }
}
