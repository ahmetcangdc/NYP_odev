using System;

namespace diziler;
class Program
{
    static void Main()
    {
        int[] sayilar = new int[5];
        int toplam = 0;
        Console.WriteLine("Lütfen 5 tane sayı girin:");

        for (int i = 0; i < sayilar.Length; i++)
        {
            Console.Write($"{i + 1}. sayıyı girin: ");
           
            sayilar[i] = Convert.ToInt32(Console.ReadLine());
        }
        foreach (int sayi in sayilar)
        {
            toplam += sayi;
        }
        Console.WriteLine($"sayıların toplamı: {toplam}");
        
    }
}