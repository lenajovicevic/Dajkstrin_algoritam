using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace dajkstrin_algoritam
{
    class Graf
    {
        public int[,] tezine_grana;
        public List<Grane> povezanost;
        public char[] čvorovi;
        public int[] najmanje_rastojanje;
        public bool[] neposeceni;
        public Graf(int[,] tezine, List<Grane> pov, char[] čvor)
        {
            tezine_grana = tezine;
            povezanost = pov;
            čvorovi = čvor;
            najmanje_rastojanje = new int[čvor.Length];
            neposeceni = new bool[čvor.Length];
            for (int i = 0; i < čvor.Length; i++)
            {
                najmanje_rastojanje[i] = int.MaxValue;
                neposeceni[i] = true;
            }
        }
        public void najkraci_put(int id) 
        {
            najmanje_rastojanje[id] = 0;
            neposeceni[id] = false;
            int tr_cvor = id;
            int broj_neposecenih = čvorovi.Length;
            int najmanja_udaljenost = int.MaxValue;
            while (broj_neposecenih > 0)
            {
                for (int i = 0; i < broj_neposecenih; ++i)
                {
                    if (tezine_grana[tr_cvor, i] + najmanje_rastojanje[tr_cvor] < najmanje_rastojanje[i])
                    {
                        najmanje_rastojanje[i] = tezine_grana[tr_cvor, i] + najmanje_rastojanje[tr_cvor];
                    }
                    if (najmanje_rastojanje[i] < najmanja_udaljenost)
                    {
                        najmanja_udaljenost = najmanje_rastojanje[i];
                        tr_cvor = i;
                    }
                }
                neposeceni[tr_cvor] = false;
                broj_neposecenih--;
            }
            for (int i = 0; i < čvorovi.Length; i++)
                Console.WriteLine($"Put do {čvorovi[i]}: {najmanje_rastojanje[i]}");
        }
    }
    public class Grane
    {
        public int od { get; set; }
        public int dokle { get; set; }
        public int dužina { get; set; }
        public Grane(int Od, int Dokle, int Dužina)
        {
            od = Od;
            dokle = Dokle;
            dužina = Dužina;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Unesite broj čvorova:");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] matrica = new int[n, n];
            List<Grane> listaPovezanosti = new List<Grane>();
            char[] imenaCvorova = new char[n];
            Console.WriteLine("Unesite naziv početnog čvora:");
            char startničvor = Convert.ToChar(Console.ReadLine());
            for (int i = 0; i < n; i++) { Console.WriteLine("Unesite čvor:"); imenaCvorova[i] = Convert.ToChar(Console.ReadLine()); }
            int startniid = -1;
                for (int i = 0; i < n; i++)
                {
                    if (imenaCvorova[i] == startničvor)
                    {
                        startniid = i;
                        break;
                    }
                }
            Console.WriteLine("Unesite matricu težina (0 ako nema granu):");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Unesite težine grana povezanih sa čvorom {imenaCvorova[i]}");
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                        matrica[i, j] = 0;
                    else
                    {
                        Console.WriteLine($"Unesite težinu grane:");
                        matrica[i, j] = Convert.ToInt32(Console.ReadLine());
                    }
                    if (matrica[i, j] > 0)
                    {
                        listaPovezanosti.Add(new Grane(i, j, matrica[i, j]));
                    }
                }
            }

            Graf g = new Graf(matrica, listaPovezanosti, imenaCvorova);
            if (startniid != -1)
            {
                g.najkraci_put(startniid);
            }
            else
            {
                Console.WriteLine("Čvor nije pronađen!");
            }
        }
    }
}
