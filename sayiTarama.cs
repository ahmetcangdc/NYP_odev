using System;

class sayiTarama
{
    static void Main()
    {
        
        Console.WriteLine("break");
        for (int i = 1; i <= 10; i++)
        {
            if (i == 5)
            {
                Console.WriteLine("5e gelindi döngüden çıkılıyor");
                break; 
            }
            Console.WriteLine("Sayı: " + i);
        }

        Console.WriteLine(" continue Komutu Örneği (Tek Sayılar) ");
        
        for (int i = 1; i <= 10; i++)
        {
            if (i % 2 == 0)
            {
                continue; 
            }
            Console.WriteLine("Tek Sayı: " + i);
        }

        Console.WriteLine(" goto ");
        
        int sayac = 0;

    BaslangicNoktasi: 
        Console.WriteLine("Sayaç Değeri: " + sayac);
        sayac++;

        if (sayac < 3)
        {
            goto BaslangicNoktasi; 
        }

        Console.WriteLine("goto  bitti.");
        
      
        Console.ReadLine();
    }
}