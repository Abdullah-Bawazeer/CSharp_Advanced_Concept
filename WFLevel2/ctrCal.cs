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
    public partial class ctrCal : UserControl
    {
        public ctrCal()
        {
            InitializeComponent();
        }

        //public event Action<int> OnCalculaionComplate;

        //protected virtual void CalculationComplate(int result)
        //{
        //    Action<int> handler = OnCalculaionComplate;
        //    if (handler != null)
        //    {
        //        handler(result);
        //    }
        //}

        public class CalculationComplateEventArgs :EventArgs
        {
            public int value1 { get; }
            public int value2 { get; }
            public int result { get; }
            public CalculationComplateEventArgs(int v1 , int v2 , int rs)
            {
                this.value1 = v1;
                this.value2 = v2;
                this.result = rs;
            }
        }
        public event EventHandler<CalculationComplateEventArgs> OnCalculationComplate;

        public void RsieOnCaculationComplate(int v1 , int v2 , int rs)
        {
            RsieOnCaculationComplate(new CalculationComplateEventArgs(v1 , v2 , rs));
        }
        protected virtual void RsieOnCaculationComplate(CalculationComplateEventArgs e)
        {
            OnCalculationComplate?.Invoke(this, e);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int value1 = Convert.ToInt32(textBox1.Text);
            int value2 = Convert.ToInt32(textBox2.Text);
            int result = value1 + value2;
            rs.Text = result.ToString();
            if (OnCalculationComplate != null)
                //RsieOnCaculationComplate(value1 , value2 ,result);
                RsieOnCaculationComplate(new CalculationComplateEventArgs(value1, value2, result));

        }

        private void ctrCal_Load(object sender, EventArgs e)
        {

        }
    }
}
