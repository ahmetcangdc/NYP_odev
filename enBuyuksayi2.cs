using System;
using System.Collections.Generic; // List kullanmak için 
using System.Linq;               // Max() metodu için 
namespace enBuyuksayi2;

class Program
{
    static void Main()
    {
        List<int> sayilar = new List<int>();
        int girilenSayi;
        Console.WriteLine("Sayı giriniz( 0 durdurur ):");
        do
        {
            Console.Write("Sayı girin: ");
            girilenSayi = Convert.ToInt32(Console.ReadLine());       
            if (girilenSayi != 0)
            {
                sayilar.Add(girilenSayi);
            }
        } while (girilenSayi != 0); 
        if (sayilar.Count > 0)
        {
            int enBuyuk = sayilar.Max();
            Console.WriteLine($"Girdiğiniz en büyük sayı: {enBuyuk}");
            Console.WriteLine($"Toplam {sayilar.Count} adet sayı girdiniz.");          
        }
        else
        {
            Console.WriteLine("Hiç sayı girmediniz.");
        }
    }
}