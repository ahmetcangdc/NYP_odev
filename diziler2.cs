using System;
namespace diziler2;
class Program
{
    static void Main()
    {
      
        int[,] dizi = new int[2,2];
        int toplam = 0;

        Console.WriteLine("Dizinin elemanlarını girin:");

        
        for (int i = 0; i < 2; i++)
        {          
            for (int j = 0; j < 2; j++)
            {
                Console.Write($"Dizi[{i},{j}] elemanını girin: ");
                dizi[i, j] = Convert.ToInt32(Console.ReadLine());               
                toplam += dizi[i, j];
            }
        }
        Console.WriteLine($"Dizinin elemanların toplamı: {toplam}");
    }
}