using System;
using System.Collections.Generic;
using System.Text;

namespace ILS
{
    class Class1
    {
        private const int V = -1;

        public Class1()
        {
        }

       
        public void form_eu()
        {
            int i, j, g;
            for(int keu = 1; keu <= GV.neu; keu++)
            {
                i = GV.n + keu;
                for(int m = 0; m <= 3; m++)
                {
                    j = GV.in_neu[keu, m];
                    if (j == 0) continue;
                    if (m < 2)
                    {
                        g = 1 - 2 * m;
                        GV.w[i, j] += g * GV.z_neu[keu];
                    }
                    else
                    {
                        g = 5 - 2 * m;
                        GV.w[i, j] -= g;
                        GV.w[j, i] += g;
                    }
                }
            }
            GV.n += GV.neu;
        }

        public void form_ji()
        {
            int i, j, g;
            for (int kji = 1; kji <= GV.nji; kji++)
            {
                j = GV.n + kji;
                for (int l = 0; l <= 3; l++)
                {
                    i = GV.in_nji[kji, l];
                    if (j == 0) continue;
                    if (l < 2)
                    {
                        g = 1 - 2 * l;
                        GV.w[i, j] += g;
                        GV.w[j, i] -= g;
                       
                    }
                    else
                    {
                        g = 5 - 2 * l;
                        GV.w[i, j] += g * GV.z_nji[kji];
                    }
                }
            }
            GV.n += GV.nji;
        }

        public void form_oui()
        {
            int i, j1, j2, g;
            for(int koui = 1; koui <= GV.noui; koui++)
            {
                j1 = GV.n + koui;
                j2 = j1 + GV.noui;
                GV.w[j2, j1] = new Complex(-1,0) ;
                for(int l = 0; l <= 3; l++)
                {
                    i = GV.in_noui[koui, l];
                    if (i == 0) continue;
                    if (l < 2)
                    {
                        g = 1 - 2 * l;
                        GV.w[i, j1] += g;
                        GV.w[j1, i] -=g;
                        
                    }
                    else
                    {
                        g = 5 - 2 * l;
                        GV.w[i, j2] += g;
                    }
                }
            }
            GV.n += 2 * GV.noui;
        }
        public void form_d(ref int[,] in_d, ref float[] z_d, int nd, char td)
        {
            int i, j, g;
            for (int kd = 1; kd <= nd; kd++)
                for (int l = 0; l <= 1; l++)
                {
                    i = in_d[kd, l];
                    if (i == 0) continue;
                    for (int m = 0; m <= 1; m++)
                    {
                        j = in_d[kd, m];
                        if (j == 0) continue;
                        g = (1 - 2 * l) * (1 - 2 * m);
                        switch (td)
                        {
                            case 'R': GV.w[i, j] += g / z_d[kd]; break;
                            case 'C': GV.w[i, j] += g * GV.s * z_d[kd]; break;
                            case 'L': GV.w[i, j] += g / (GV.s * z_d[kd]); break;
                        }
                    }
                }
        }

       public  void form_s()
        {
            for (int i = 1; i <= GV.n; i++)
                GV.w[i, 0] = new Complex(0, 0);
            if (GV.lp != 0)
                GV.w[GV.lp, 0] = new Complex(-1, 0);
            if (GV.lm != 0)
                GV.w[GV.lm, 0] = new Complex(1, 0);
        }
        public static void form_w()
        {
            int i, j;
            double t;
            for (i = 0; i <= GV.n; i++)
                for (j = 0; j <= GV.n; j++)
                {
                    t = GV.b[i, j];
                    if (t != 0) t *= GV.om;
                    GV.w[i, j] = new Complex(GV.a[i, j], t);
                }
        }
    }
}
