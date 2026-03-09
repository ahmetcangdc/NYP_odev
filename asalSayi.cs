using System;

class asalSayi
{
    static void Main ()
    {
        Console.Write("Bir sayı giriniz: ");
        int a = Convert.ToInt32(Console.ReadLine());
        int sayac = 0;

       
        for (int i = 1; i <= a; i++)
        {
            if (a % i == 0) sayac++;
        }

        
        if (sayac == 2)
            Console.WriteLine("Sayınız asaldır");
        else
            Console.WriteLine("Sayınız asal değildir");
    }
}