using Gestion_prouctos;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Gestion_prouctos
{
    class producto
    {
        string Nombre { get; set; }
        int Precio { get; set; }
        int Cantidad { get; set; }

    }
}
class Program
{
    static void Main(string[] args)
    {
        producto p1 = new producto(); // esto es una Instanciacion
        Console.WriteLine("==== Inventario ====");
        Console.WriteLine($"Nombre: Usb Killer");
        Console.WriteLine($"Precio: 2,000,000 Bolivares");
        Console.WriteLine($"Cantidad: 13 ");

        producto p2 = new producto();
        Console.WriteLine("==== Inventario ====");
        Console.WriteLine($"Nombre: Amplificador de wifi");
        Console.WriteLine($"Precio: 8,000,000 Bolivares");
        Console.WriteLine($"Cantidad: 5 ");

        producto p3 = new producto();
        Console.WriteLine("==== Inventario ====");
        Console.WriteLine($"Nombre: Memoria DDR5 16GB 3200 HZ");
        Console.WriteLine($"Precio: 30,000,000 USD");
        Console.WriteLine($"Cantidad: 2 ");

        Console.ReadKey();
    }
}


