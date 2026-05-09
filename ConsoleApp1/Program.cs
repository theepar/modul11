using System;
using AljabarLibraries;

namespace TP_MODUL11_103022400016
{
    class Program
    {
        static void Main(string[] args)
        {
            double[] persamaan1 = { 1, -3, -10 };
            double[] akar = Aljabar.AkarPersamaanKuadrat(persamaan1);
            Console.WriteLine($"Akar dari x^2 - 3x - 10: {{{akar[0]}, {akar[1]}}}");

            double[] persamaan2 = { 2, -3 };
            double[] hasilKuadrat = Aljabar.HasilKuadrat(persamaan2);
            Console.WriteLine($"Hasil kuadrat dari (2x - 3): {{{hasilKuadrat[0]}, {hasilKuadrat[1]}, {hasilKuadrat[2]}}}");

            Console.ReadLine();
        }
    }
}