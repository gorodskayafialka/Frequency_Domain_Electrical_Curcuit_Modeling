using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace ILS
{
    public partial class FILE : Form
    {
        public FILE()
        {
            InitializeComponent();
        }

        private void IDC_FILEOK_BUTTON_Click(object sender, EventArgs e)
        {
            switch (GV.k)
            {
                case 0:
                    GV.filename = m_file.Text;
                    if (GV.filename != "")
                        fileout(GV.filename);
                    else
                        MessageBox.Show("Введите имя файла");
                    break;
                case 1:
                    GV.filename = m_file.Text;
                    try
                    {
                        filein(GV.filename);
                    }
                    catch (Exception err)
                    {
                        throw new Exception(err.Message);
                    }

                    break;
            }
            this.Close();
        }

        //Вывод описания схемы в файл
        private void fileout(String filename)      
        {
            StreamWriter fout = new StreamWriter(GV.filename);
            String str = "";
            int i;
            str = GV.nv.ToString() + " " + GV.nr.ToString() + " " + GV.nc.ToString() + " " + GV.nl.ToString();

            fout.WriteLine(str);
            for (i = 1; i <= GV.nr; i++)
            {
                str = GV.in_r[i, 0].ToString() + " " + GV.in_r[i, 1].ToString() + " "
                    + GV.z_r[i].ToString();
                fout.WriteLine(str);

            }

            for (i = 1; i <= GV.nc; i++)
            {
                str = GV.in_c[i, 0].ToString() + " " + GV.in_c[i, 1].ToString() + " "
                    + GV.z_c[i].ToString();
                fout.WriteLine(str);
            }

            for (i = 1; i <= GV.nl; i++)
            {
                str = GV.in_l[i, 0].ToString() + " " + GV.in_l[i, 1].ToString() + " "
                    + GV.z_l[i].ToString();
                fout.WriteLine(str);
            }
            
            fout.Close();
        }


        //Ввод описания схемы из файла
        private void filein(String filename)      
        {
            StreamReader fin = new StreamReader(GV.filename);
            char[] sep = { ' ' };
            string str = "";
            str = fin.ReadLine();
            String[] s = str.Split(sep, 4);//Значение второго аргумента!!!
            GV.nv = Int32.Parse(s[0]);
            GV.nr = Int32.Parse(s[1]);
            GV.nc = Int32.Parse(s[2]);
            GV.nl = Int32.Parse(s[3]);
            
            for (int i = 1; i <= GV.nr; i++)
            {
                str = fin.ReadLine();
                s = str.Split(sep, 3);
                GV.in_r[i, 0] = Int32.Parse(s[0]);
                GV.in_r[i, 1] = Int32.Parse(s[1]);
                GV.z_r[i] = Single.Parse(s[2]);
            }

            for (int i = 1; i <= GV.nc; i++)
            {
                str = fin.ReadLine();
                s = str.Split(sep, 3);
                GV.in_c[i, 0] = Int32.Parse(s[0]);
                GV.in_c[i, 1] = Int32.Parse(s[1]);
                GV.z_c[i] = Single.Parse(s[2]);
            }

            for (int i = 1; i <= GV.nl; i++)
            {
                str = fin.ReadLine();
                s = str.Split(sep, 3);
                GV.in_l[i, 0] = Int32.Parse(s[0]);
                GV.in_l[i, 1] = Int32.Parse(s[1]);
                GV.z_l[i] = Single.Parse(s[2]);
            }
            str = fin.ReadLine();
            s = str.Split(sep, 3);
            GV.neu = Int32.Parse(s[0]);
            GV.nji = Int32.Parse(s[1]);
            GV.noui = Int32.Parse(s[2]);
            for (int i = 1; i <= GV.neu; i++)
            {
                str = fin.ReadLine();
                s = str.Split(sep, 5);
                GV.in_neu[i, 0] = Int32.Parse(s[0]);
                GV.in_neu[i, 1] = Int32.Parse(s[1]);
                GV.in_neu[i, 2] = Int32.Parse(s[2]);
                GV.in_neu[i, 3] = Int32.Parse(s[3]);
                GV.z_neu[i] = Single.Parse(s[4]);
            }
            for (int i = 1; i <= GV.nji; i++)
            {
                str = fin.ReadLine();
                s = str.Split(sep, 5);
                GV.in_nji[i, 0] = Int32.Parse(s[0]);
                GV.in_nji[i, 1] = Int32.Parse(s[1]);
                GV.in_nji[i, 2] = Int32.Parse(s[2]);
                GV.in_nji[i, 3] = Int32.Parse(s[3]);
                GV.z_nji[i] = Single.Parse(s[4]);
            }
            for (int i = 1; i <= GV.noui; i++)
            {
                str = fin.ReadLine();
                s = str.Split(sep, 4);
                GV.in_noui[i, 0] = Int32.Parse(s[0]);
                GV.in_noui[i, 1] = Int32.Parse(s[1]);
                GV.in_noui[i, 2] = Int32.Parse(s[2]);
                GV.in_noui[i, 3] = Int32.Parse(s[3]);
            }

            fin.Close();
        }

    }
}
