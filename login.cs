namespace Resturent
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();

            textBox1.Text = "Enter Name";
            textBox1.ForeColor = Color.Gray;

            textBox2.Text = "Enter Phone";
            textBox2.ForeColor = Color.Gray;
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Enter Name")
            {
                textBox1.Text = "";
                textBox1.ForeColor = Color.Black;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                textBox1.Text = "Enter Name";
                textBox1.ForeColor = Color.Gray;
            }
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (textBox2.Text == "Enter Phone")
            {
                textBox2.Text = "";
                textBox2.ForeColor = Color.Black;
            }
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                textBox2.Text = "Enter Phone";
                textBox2.ForeColor = Color.Gray;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Enter Name" || textBox2.Text == "Enter Phone")
            {
                MessageBox.Show("Please enter your details properly.");
                return;
            }

            Customer cust = new Customer(textBox1.Text, textBox2.Text);
            Form1 menuForm = new Form1(cust);
            // علشان ميعلقش
            menuForm.FormClosed += (s, args) => Application.Exit();

            menuForm.Show();
            this.Hide();
        }

        private void login_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
