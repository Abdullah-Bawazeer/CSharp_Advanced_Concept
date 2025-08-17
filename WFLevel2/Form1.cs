namespace WFLevel2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.DataBack += DataBack_Form2;
            frm.ShowDialog();
        }

        private void DataBack_Form2(object sender, int personId)
        {
            textBox1.Text = personId.ToString();
        }
    }
}
