using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ILS
{
    public partial class Ntu : Form
    {
        public Ntu()
        {
            InitializeComponent();
        }

        private void buttonNtu_Click(object sender, EventArgs e)
        {
            GV.in_ntu[3,0] = Int32.Parse(textNtuN1_1.Text);
            GV.in_ntu[3,1] = Int32.Parse(textNtuN1.Text);
            GV.in_ntu[3,2] = Int32.Parse(textNtuN2_1.Text);
            GV.in_ntu[3,3] = Int32.Parse(textNtuN2.Text);
            GV.z_ntu[0] = Single.Parse(textNtuNominal.Text);
            this.Close();
        }
    }
}
