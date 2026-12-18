using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ILS
{
    public partial class INT : Form
    {
        public INT()
        {
            InitializeComponent();
        }

        private void IDC_INP_Click(object sender, EventArgs e)
        {
           
        }

        private void IDC_BACK_Click(object sender, EventArgs e)
        {
            //IDC_EXPLORER.GoBack();
        }

        private void IDC_FORWARD_Click(object sender, EventArgs e)
        {
            //IDC_EXPLORER.GoForward();
        }

        private void IDC_STOP_Click(object sender, EventArgs e)
        {
            //IDC_EXPLORER.Stop();

//            IDC_PROGRESS.Value = 0;
        }

        private void IDC_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("explorer.exe","http://127.0.0.1/MF/beg.html");
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("explorer.exe","http://127.0.0.1/MF/Int3d.html");
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("explorer.exe", "http://127.0.0.1/MF/ParamComp.html ");
        }

        private void linkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("explorer.exe", "http://yandex.ru ");
        }

        private void linkLabel5_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("explorer.exe", "http://mail.ru ");
        }
    }
}
