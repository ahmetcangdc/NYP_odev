using System;

class enBuyukSayi
{
    static void Main()
    {
        Console.Write("1. sayıyı giriniz: ");
        int s1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("2. sayıyı giriniz: ");
        int s2 = Convert.ToInt32(Console.ReadLine());

        Console.Write("3. sayıyı giriniz: ");
        int s3 = Convert.ToInt32(Console.ReadLine());

        int enBuyuk;

        // Mantıksal karşılaştırma
        if (s1 >= s2 && s1 >= s3)
        {
            enBuyuk = s1;
        }
        else if (s2 >= s1 && s2 >= s3)
        {
            enBuyuk = s2;
        }
        else
        {
            enBuyuk = s3;
        }

        Console.WriteLine($"\n en büyüğü: {enBuyuk}");
    }
}