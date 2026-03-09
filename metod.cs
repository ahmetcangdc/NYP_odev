using System;
namespace metod;
class Program
{
    static void Main()
    {        
        double sonuc = OrtalamaHesapla(15, 20);
        Console.WriteLine("sayiların ortalamasi: " + sonuc);
    }  
    static double OrtalamaHesapla(double sayi1, double sayi2) 
    {
        double ortalama = (sayi1 + sayi2) / 2;       
        return ortalama; 
    }
}