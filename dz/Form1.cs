namespace dz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            button1.Enabled = false;
            radioButton1.Enabled = false;
            radioButton2.Enabled = false;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                button1.Enabled = true;
            }
            else
            {
                button1.Enabled = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            radioButton1.Enabled = true;
            radioButton2.Enabled = true;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                string path = Path.Combine(Application.StartupPath, "Resources", "YrthTmver.png");
                MessageBox.Show("Looking for: " + path + "\nExists: " + File.Exists(path));
                pictureBox1.Image = Image.FromFile(path);
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                string path = Path.Combine(Application.StartupPath, "Resources", "6f1a91519c24b62e0b3ce2ba0103ff98.jpg");
                MessageBox.Show("Looking for: " + path + "\nExists: " + File.Exists(path));
                pictureBox1.Image = Image.FromFile(path);
            }
        }
    }
}
