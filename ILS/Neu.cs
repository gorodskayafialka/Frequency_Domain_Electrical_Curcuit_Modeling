using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ILS
{
    public partial class Neu : Form
    {
        public Neu()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int i = Int32.Parse(textNumber.Text);
            GV.in_neu[i,0] = Int32.Parse(textNeuN1_1.Text);
            GV.in_neu[i,1] = Int32.Parse(textNeuN1.Text);        
            GV.in_neu[i,2] = Int32.Parse(textN2.Text);
            GV.in_neu[i,3] = Int32.Parse(textN2_1.Text);   
            GV.z_neu[i] = Single.Parse(textNominal.Text);
            i++;
            if (i <= GV.neu)
            {
                textNeuN1_1.Text = "0";
                textNeuN1.Text = "0";
                textN2.Text = "0";
                textN2_1.Text = "0";
                textNominal.Text = "0";
                textNumber.Text = i.ToString();
                textNeuN1_1.Focus();
            }
            else
            this.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
