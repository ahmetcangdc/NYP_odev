using System;

class Program
{
    static void Main()
    {
       
        Console.Write("Lütfen 'a' sayısını giriniz: ");
        int a = Convert.ToInt32(Console.ReadLine());

        
        Console.Write("Lütfen 'b' sayısını giriniz: ");
        int b = Convert.ToInt32(Console.ReadLine());


        if (b == 0)
        {
            Console.WriteLine("Bir sayı 0'a bölünemez");
        }
        else if (a % b == 0)
        {
            
            Console.WriteLine($"{a} sayısı {b} sayısına tam bölünüyor.");
        }
        else
        {
            Console.WriteLine($"{a} sayısı {b} sayısına tam bölünmüyor. Kalan: {a % b}");
        }
    }
}