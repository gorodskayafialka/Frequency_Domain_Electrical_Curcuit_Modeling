using System;
using System.Collections.Generic;
using System.Text;

namespace ILS
{
    class GV
    {
        public static int M = 100, MR = 50, MC = 50, ML = 20, MF = 20;
        public static int n, nv, nr, nc, nl, k, nf, lp, lm, kp, km, neu, ntu, nji, noui;
        public static int[,] in_r = new int[MR + 1, 2];
        public static float[] z_r = new float[MR + 1];
        public static int[,] in_c = new int[MC + 1, 2];
        public static float[] z_c = new float[MC + 1];
        public static int[,] in_l = new int[ML + 1, 2];
        public static float[] z_l = new float[ML + 1];
        public static int[,] in_ou = new int[MR + 1, 4];
        public static float[] z_ou = new float[MR + 1];
        public static int[,] in_neu = new int[MR + 1, 5];
        public static float[] z_neu = new float[MR+1];
        public static int[,] in_nji = new int[MR + 1, 5];
        public static float[] z_nji = new float[MR + 1];
        public static int[,] in_noui = new int[MR + 1, 5];
        public static int[,] in_ntu = new int[MR + 1, 5];
        public static float[] z_ntu = new float[MR + 1];
        public static float[] f = new float[MF + 1];
        public static Complex s;
        public static Complex[,] w = new Complex[M + 1, M + 1];
        public static float[] kum = new float[MF + 1];
        public static float[] kua = new float[MF + 1];
        public static float[] rim = new float[MF + 1];
        public static float[] ria = new float[MF + 1];
        public static float[] rom = new float[MF + 1];
        public static float[] roa = new float[MF + 1];
        public static String filename;
        public static bool flag = false;
        public static double[,] a = new double[M + 1, M + 1];
        public static double[,] b = new double[M + 1, M + 1];
        public static double om;
    }
}
