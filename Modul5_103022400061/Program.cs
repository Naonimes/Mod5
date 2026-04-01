// See https://aka.ms/new-console-template for more information
using Modul5_103022400061;
using System;


public class main
{
    public static void Main(string[] args)
    {
        PemrosesData T1 = new PemrosesData();
        int t1, t2, t3;
        t1 = 10;
        t2 = 30;
        t3 = 22;
        Console.WriteLine(T1.NilaiTerbesar(t1, t2, t3));
    }
}