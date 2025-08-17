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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void ctrCal1_OnCalculationComplate(object sender, WFLevel2.ctrCal.CalculationComplateEventArgs e)
        {
            MessageBox.Show(e.value1 + "  + " + e.value2 + " = " + e.result, "result", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
