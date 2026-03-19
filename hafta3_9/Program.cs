using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        
        Queue<int> kuyruk = new Queue<int>();

        
        kuyruk.Enqueue(101);
        kuyruk.Enqueue(203);
        kuyruk.Enqueue(305);
        kuyruk.Enqueue(407);
        kuyruk.Enqueue(509);

        
        Console.Write("Bir ürün kodu girin: ");
        int kod = Convert.ToInt32(Console.ReadLine());

        
        if (kuyruk.Contains(kod))
        {
            Console.WriteLine("Ürün mevcut");
        }
        else
        {
            Console.WriteLine("Ürün yok");
        }

        
        kuyruk.Clear();

        
        Console.WriteLine("Kuyruk temizlendi.");
        Console.WriteLine("Kuyruktaki eleman sayısı: " + kuyruk.Count);
    }
}