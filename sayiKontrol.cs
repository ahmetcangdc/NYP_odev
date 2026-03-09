using System;

class sayiKontrol
{
    static void Main()
    {
        Console.Write("Lütfen bir sayı giriniz: ");
        string giris = Console.ReadLine();

        
        if (int.TryParse(giris, out int sayi))
        {
            
            if (sayi > 10)
            {
                Console.WriteLine($"Girdiğiniz sayı ({sayi}) 10dan büyüktür");
            }
            else if (sayi == 10)
            {
                Console.WriteLine("Girdiğiniz sayı  10dur");
            }
            else
            {
                Console.WriteLine($"Girdiğiniz sayı ({sayi}), 10dan küçüktür");
            }
        }
        else
        {
            Console.WriteLine(" Geçersiz sayi");
        }
    }
}