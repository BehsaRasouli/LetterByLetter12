namespace LetterByLetter
{
    public partial class Form1 : Form
    {
        string array = "IAMBEHSARASOULI";
        int i = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text = array[i].ToString();
            i++;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
