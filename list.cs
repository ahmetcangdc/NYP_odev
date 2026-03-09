using System;
using System.Collections.Generic;
namespace list

{
    static void Main()
    {
        // List koleksiyonu tanımlama
        List<int> asalSayilar = new List<int> { 2, 3, 5, 7, 11, 13, 17, 19, 23, 29 };

        Console.WriteLine("İlk 10 Asal :");
        foreach (int sayi in asalSayilar)
        {
            Console.Write(sayi + " ");
        }
    }
}