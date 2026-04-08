using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace Araç_Bilgi_Sistemi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            arac[] otopark = new arac[3];

            for (int i = 0; i < 3; i++)
            {

                otopark[i] = new arac();

                Console.WriteLine((i + 1) + ". markayı giriniz:");
                otopark[i].marka = Console.ReadLine();

                Console.WriteLine((i + 1) + ". hızı giriniz:");
                otopark[i].hiz = int.Parse(Console.ReadLine());

                Console.WriteLine((i + 1) + ". yakıtı giriniz:");
                otopark[i].yakit = int.Parse(Console.ReadLine());
            }
            Console.Clear();
            for (int i = 0; i < otopark.Length; i++)
            {
                otopark[i].BilgiYazdir();
            }

            arac hizli = otopark[0];
            foreach (var tasit in otopark)
            {
                if (tasit.hiz>hizli.hiz)

                    hizli = tasit;
               



            }
            Console.WriteLine("En hızlı araç  " + hizli.marka);
            arac benzin = otopark[0];
            foreach(var gas in otopark)
            {
                if(gas.yakit==0)
                    
                Console.WriteLine("Yakıtı biten araç " +gas.marka);

            }
        }
        class arac
        {
            public string marka;
            public int hiz;
            public int yakit;



            public void HizArtir(int miktar)
            {
                hiz += miktar;

            }
            public void FrenYap(int miktar)
            {
                hiz -= miktar;
                if(hiz < 0)
                    hiz=0; 



            }
            public void YakitTuket(int miktar)
            {
                yakit -= miktar;
                if(yakit<0)
                    yakit=0;


            }
            public void BilgiYazdir()
            {


                Console.WriteLine("Marka: " + marka + " - Hız: " + hiz + " - Yakıt: " + yakit);

            }

        }

    }
}

