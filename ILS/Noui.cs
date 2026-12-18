using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ILS
{
    public partial class Noui : Form
    {
        public Noui()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void buttonNoui_Click(object sender, EventArgs e)
        {
            int i = Int32.Parse(textNouiNumber.Text);
            GV.in_noui[i, 0] = Int32.Parse(textNouiN1_1.Text);
            GV.in_noui[i, 1] = Int32.Parse(textNouiN1.Text);
            GV.in_noui[i, 2] = Int32.Parse(textNouiN2_1.Text);
            GV.in_noui[i, 3] = Int32.Parse(textNouiN2.Text);
           i++;
            if (i <= GV.noui)
            {
                textNouiN1_1.Text = "0";
                textNouiN1.Text = "0";
                textNouiN2_1.Text = "0";
                textNouiN2_1.Text = "0";
                textNouiNumber.Text = i.ToString();
                textNouiN1_1.Focus();
            }
            else
                this.Close();
        }
    }
}
    

