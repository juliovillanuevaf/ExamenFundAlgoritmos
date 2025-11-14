using System;

class Program
{
    static void Main()
    {
        double precio_producto, subtotal, igv_calculado, total_a_pagar;
        int cantidad_comprada;

        Console.WriteLine("Ingrese el precio unitario del producto:");
        precio_producto = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese la cantidad de unidades compradas:");
        cantidad_comprada = Convert.ToInt32(Console.ReadLine());

        subtotal = precio_producto * cantidad_comprada;
        igv_calculado = subtotal * 0.18;
        total_a_pagar = subtotal + igv_calculado;

        Console.WriteLine("--- RESUMEN DE COMPRA ---");
        Console.WriteLine("Subtotal: " + subtotal);
        Console.WriteLine("IGV (18%): " + igv_calculado);
        Console.WriteLine("Total a pagar: " + total_a_pagar);
    }
}
