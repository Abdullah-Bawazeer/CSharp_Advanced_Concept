using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFLevel2
{
    public partial class Form2 : Form
    {
        public delegate void DataBackEventHnadler(object sender, int PersonID);

        public event DataBackEventHnadler DataBack;

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int personId = int.Parse(textBox1.Text);
            DataBack?.Invoke(this, personId);
            this.Close();
        }
    }
}
