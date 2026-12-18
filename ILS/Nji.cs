using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ILS
{
    public partial class Nji : Form
    {
        public Nji()
        {
            InitializeComponent();
        }

        private void textNjiNominal_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonNji_Click(object sender, EventArgs e)
        {
            int i = Int32.Parse(njiNumberText.Text);
            GV.in_nji[i, 0] = Int32.Parse(textNjiN1_1.Text);
            GV.in_nji[i, 1] = Int32.Parse(textNjiN1.Text);
            GV.in_nji[i, 2] = Int32.Parse(textNjiN2_1.Text);
            GV.in_nji[i, 3] = Int32.Parse(textNjiN2.Text);
            GV.z_nji[i] = Single.Parse(textNjiNominal.Text);
            i++;
            if (i <= GV.nji)
            {
                textNjiN1_1.Text = "0";
                textNjiN1.Text = "0";
                textNjiN2_1.Text = "0";
                textNjiN2_1.Text = "0";
                textNjiNominal.Text = "0";
                njiNumberText.Text = i.ToString();
                textNjiN1_1.Focus();
            }
            else
                this.Close();
        }
    }
}
