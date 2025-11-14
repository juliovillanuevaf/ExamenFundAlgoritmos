using System;

class Program
{
    static void Main()
    {
        string nombre, estado;
        double nota1, nota2, nota3, promedio;

        Console.WriteLine("Ingrese el nombre del estudiante (FIN para terminar):");
        nombre = Console.ReadLine();

        while (nombre != "FIN")
        {
            Console.WriteLine("Ingrese la primera nota:");
            nota1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Ingrese la segunda nota:");
            nota2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Ingrese la tercera nota:");
            nota3 = Convert.ToDouble(Console.ReadLine());

            promedio = (nota1 + nota2 + nota3) / 3;

            if (promedio >= 0 && promedio <= 10)
                estado = "Desaprobado";
            else if (promedio >= 11 && promedio <= 14)
                estado = "Recuperación";
            else if (promedio >= 15 && promedio <= 20)
                estado = "Aprobado";
            else
                estado = "Nota inválida";

            Console.WriteLine($"Hola {nombre}, tu estado es: {estado}");
            Console.WriteLine();

            Console.WriteLine("Ingrese el nombre del siguiente estudiante (FIN para terminar):");
            nombre = Console.ReadLine();
        }
    }
}
