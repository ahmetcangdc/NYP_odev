using System;
using System.Collections.Generic; 

namespace dictionary;
class Program
{
    static void Main()
    {      
        Dictionary<int, string> ogrenciler = new Dictionary<int, string>();      
        ogrenciler.Add(101, "Ahmet Yılmaz");
        ogrenciler.Add(102, "Ayşe Demir");
        ogrenciler.Add(103, "Mehmet Kaya");
        Console.WriteLine("Öğrenci Listesi");     
        foreach (KeyValuePair<int, string> ogrenci in ogrenciler)
        {
            Console.WriteLine($"Numara: {ogrenci.Key} - Adı: {ogrenci.Value}");
        }
    }
}