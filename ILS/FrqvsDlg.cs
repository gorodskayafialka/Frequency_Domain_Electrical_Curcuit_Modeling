using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ILS
{
    public partial class FrqvsDlg : Form
    {
        public FrqvsDlg()
        {
            InitializeComponent();
        }

        private void FrqvsDlg_Load(object sender, EventArgs e)
        {

        }

        private void ID_EXIT_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void write_out()
        {
            System.IO.StreamWriter fout = new System.IO.StreamWriter("PR.txt");
            String str;
            str = DateTime.Now.Day.ToString() + "." + DateTime.Now.Month.ToString() + "." +
            DateTime.Now.Year.ToString() + "  " + DateTime.Now.Hour.ToString() + ":" +
            DateTime.Now.Minute.ToString() + ":" + DateTime.Now.Second.ToString();
            fout.WriteLine(str);
            str = "Описание компонентов";
            fout.WriteLine(str);
            //Описание резисторов
            if (GV.nr != 0)
            {
                str = "Резисторы";
                fout.WriteLine(str);
                str = String.Format("		n+ 	n- R(ком)");
                fout.WriteLine(str);
                for (int kr = 1; kr <= GV.nr; kr++)
                {
                    str = String.Format("R{0:D}{1,10:D}{2,10:D}{3,10:F}",
                    kr, GV.in_r[kr, 0], GV.in_r[kr, 1], GV.z_r[kr]);
                    fout.WriteLine(str);
                }
            }
            //...
            str = "Результаты моделирования";
            fout.WriteLine(str);
            if ((GV.lp == 1) && (GV.lm == 0) && (GV.kp == 2) && (GV.km == 0))
            {
                str = " f кГц 	 kum 	 kua 	 rim 	 ria 	 rom 	 roa";
                fout.WriteLine(str);
                for (int kf = 1; kf <= GV.nf; kf++)
                {
                    str = String.Format("{0,10:F2}{1,12:E2}{2,10:F2}" +
                    "{3,12:E2}{4,10:F2}{5,12:E2}{6,10:F2}",
                    GV.f[kf], GV.kum[kf], GV.kua[kf], GV.rim[kf],
                    GV.ria[kf], GV.rom[kf], GV.roa[kf]);
                    fout.WriteLine(str);
                }
            }
            else
            {
                str = " f кГц 	 kum 	 kua 	 rim 	 ria";
                fout.WriteLine(str);
                for (int kf = 1; kf <= GV.nf; kf++)
                {
                    str = String.Format("{0,10:F2}{1,12:E2}{2,10:F2}{3,12:E2}{4,10:F2}",
                    GV.f[kf], GV.kum[kf], GV.kua[kf], GV.rim[kf], GV.ria[kf]);
                    fout.WriteLine(str);
                }
            }
            fout.Close();
            MessageBox.Show("Описание и результаты выведены в файл  PR.txt");
        }

        private void OnCalc()
        {
            Class1 class1 = new Class1();
            SF sf = new SF();
            for (int i = 0; i <= GV.M; i++)
                for (int j = 0; j <= GV.M; j++)
                {
                    GV.w[i, j] = new Complex(0, 0);
                }
            GV.n = GV.nv;
            for (int kf = 1; kf <= GV.nf; kf++)
            {
                GV.s = new Complex(0.0, 2 * 3.141593 * GV.f[kf]);
            //    GV.n = GV.nv;
                //Формирование частных матриц компонентов
                class1.form_d(ref GV.in_r, ref GV.z_r, GV.nr, 'R');
                class1.form_d(ref GV.in_c, ref GV.z_c, GV.nc, 'C');
                class1.form_d(ref GV.in_l, ref GV.z_l, GV.nl, 'L');
                //….
                //Формирование задающего источника
                class1.form_s();
                // ИТУТ ИНУН ИТУТ
                class1.form_eu();
                class1.form_ji();
                class1.form_oui();
              
            
                //Адаптивный расчет передаточных функций
                if ((GV.lp == 1) && (GV.lm == 0) && (GV.kp == 2) && (GV.km == 0))
                {
                    sf.st();
                    sf.sf1(kf);
                }
                else
                {
                    sf.gauss_c();
                    sf.sf2(kf);
                }
            }
            //Вывод результатов моделирования
            string str = "";
            str = "Результаты моделирования ";
            textBox1.AppendText(str + "\r\n");
            if ((GV.lp == 1) && (GV.lm == 0) && (GV.kp == 2) && (GV.km == 0))
            {
                str = String.Format("{0,-15:F2}{1,-16:E2}{2,-16:F2}" +
                    "{3,-19:E2}{4,-16:F2}{5,-19:E2}{6,-19:F2}",
                    "f кГц", "kum", "kua", "rim",
                    "ria", "rom", "roa");//"    f кГц \t kum \t kua \t rim \t ria \t rom \t roa";
                textBox1.AppendText(str + "\r\n");
                for (int kf = 1; kf <= GV.nf; kf++)
                {
                    str = String.Format("{0,-15:F2}{1,-15:E2}{2,-15:F2}" +
                    "{3,-15:E2}{4,-15:F2}{5,-15:E2}{6,-15:F2}",
                    GV.f[kf], GV.kum[kf], GV.kua[kf], GV.rim[kf],
                    GV.ria[kf], GV.rom[kf], GV.roa[kf]);
                    textBox1.AppendText(str + "\r\n");
                }
            }
            else
            {
                str = String.Format("{0,-15:F2}{1,-16:E2}{2,-16:F2}" +
                    "{3,-19:E2}{4,-15:F2}",
                    "f кГц", "kum", "kua", "rim",
                    "ria");//"    f кГц \t kum \t kua \t rim \t ria";
                textBox1.AppendText(str + "\r\n");
                for (int kf = 1; kf <= GV.nf; kf++)
                {
                    str = String.Format("{0,-15:F2}{1,-15:E2}{2,-15:F2}" +
                    "{3,-15:E2}{4,-15:F2}",
                    GV.f[kf], GV.kum[kf], GV.kua[kf], GV.rim[kf], GV.ria[kf]);
                    textBox1.AppendText(str + "\r\n");
                }
            }
            // Вывод результатов расчета в файл
            DialogResult res = MessageBox.Show("Выводить результаты в файл?",
            "Вывод результатов", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
                write_out();
            MessageBox.Show("Выберите в меню дальнейший режим работы",
            "Режим работы", MessageBoxButtons.OK);
        }



        private void ID_CONS_Click(object sender, EventArgs e)
        {
            SIZE size = new SIZE();
            size.ShowDialog(this);
            size.Dispose();
            // операторы вызова диалоговой панели R
            if (GV.nr > 0)
            {
                R ir = new R();
                ir.ShowDialog(this);
                ir.Dispose();
            }
            // операторы вызова диалоговой панели C
            if (GV.nc > 0)
            {
                C ic = new C();
                ic.ShowDialog(this);
                ic.Dispose();
            }
            // операторы вызова диалоговой панели L
            if (GV.nl > 0)
            {
                L il = new L();
                il.ShowDialog(this);
                il.Dispose();
            }

            DialogResult res = MessageBox.Show("Выводить описание схемы в файл?", "Вывод в файл", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                FILE ofile = new FILE();
                GV.k = 0;
                ofile.ShowDialog(this);
                ofile.Dispose();
            }
            F f = new F();
            f.ShowDialog(this);
            f.Dispose();
            IO io = new IO();
            io.ShowDialog(this);
            io.Dispose();
            if (GV.neu > 0)
            {
                Neu form2 = new Neu();
                form2.ShowDialog(this);
                form2.Dispose();
            }
            if (GV.nji > 0)
            {
                Nji form = new Nji();
                form.ShowDialog(this);
                form.Dispose();
            }
            if (GV.ntu > 0) { 
            Ntu form3 = new Ntu();
            form3.ShowDialog(this);
                form3.Dispose();
                 }
            if (GV.noui > 0)
            {
                Noui form4 = new Noui();
                form4.ShowDialog(this);
                form4.Dispose();
            }
            OnCalc();

        }
        private void ID_RED_Click(object sender, EventArgs e)

        {
            RED red = new RED();
            red.ShowDialog(this);
            red.Dispose();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void ID_FILE_Click(object sender, EventArgs e)
        {
            GV.k = 1;
            FILE file = new FILE();
            try
            {
                file.ShowDialog(this);
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
                return;
            }
            file.Dispose();
            F f = new F();
            f.ShowDialog(this);
            f.Dispose();
            IO io = new IO();
            io.ShowDialog(this);
            io.Dispose();
            

        }

        private void ID_F_Click(object sender, EventArgs e)

        {
            F f = new F();
            f.ShowDialog(this);
            f.Dispose();
        }

        private void ID_IO_Click(object sender, EventArgs e)

        {
            IO io = new IO();
            io.ShowDialog(this);
            io.Dispose();

        }
       private void ID_INTERNET_Click(object sender,EventArgs e)
        {
            INT io = new INT();
            io.ShowDialog(this);
            io.Dispose();
        }

        private void ID_CALC_Click(object sender, EventArgs e)
        {
            OnCalc();
        }
    }
}
