using System;

class Program
{
    const double PI = 3.1415926535;

    // Función que devuelve área y perímetro de un cuadrado
    static (double area, double perimetro) CalcularCuadrado(double lado)
    {
        return (lado * lado, 4 * lado);
    }

    // Función que devuelve área y perímetro de un rectángulo
    static (double area, double perimetro) CalcularRectangulo(double baseRect, double altura)
    {
        return (baseRect * altura, 2 * (baseRect + altura));
    }

    // Función que devuelve área y perímetro de un círculo
    static (double area, double perimetro) CalcularCirculo(double radio)
    {
        return (PI * radio * radio, 2 * PI * radio);
    }

    // Función para mostrar el menú
    static int MostrarMenu()
    {
        Console.WriteLine("--- Calculadora Geométrica ---");
        Console.WriteLine("1. Cuadrado");
        Console.WriteLine("2. Rectángulo");
        Console.WriteLine("3. Círculo");
        Console.WriteLine("4. Salir");
        Console.WriteLine("----------------------------");
        Console.Write("Ingrese su opción: ");
        return Convert.ToInt32(Console.ReadLine());
    }

    static void Main()
    {
        int opcion;

        do
        {
            opcion = MostrarMenu();
            Console.WriteLine();

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese el lado del cuadrado: ");
                    double lado = Convert.ToDouble(Console.ReadLine());
                    var resultadoCuadrado = CalcularCuadrado(lado);
                    Console.WriteLine($"Área: {resultadoCuadrado.area:F2}");
                    Console.WriteLine($"Perímetro: {resultadoCuadrado.perimetro:F2}");
                    break;

                case 2:
                    Console.Write("Ingrese la base del rectángulo: ");
                    double baseRect = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Ingrese la altura del rectángulo: ");
                    double altura = Convert.ToDouble(Console.ReadLine());
                    var resultadoRect = CalcularRectangulo(baseRect, altura);
                    Console.WriteLine($"Área: {resultadoRect.area:F2}");
                    Console.WriteLine($"Perímetro: {resultadoRect.perimetro:F2}");
                    break;

                case 3:
                    Console.Write("Ingrese el radio del círculo: ");
                    double radio = Convert.ToDouble(Console.ReadLine());
                    var resultadoCirculo = CalcularCirculo(radio);
                    Console.WriteLine($"Área: {resultadoCirculo.area:F2}");
                    Console.WriteLine($"Perímetro: {resultadoCirculo.perimetro:F2}");
                    break;

                case 4:
                    Console.WriteLine("Saliendo del sistema... ¡Hasta pronto!");
                    break;

                default:
                    Console.WriteLine("¡Error! Opción no válida.");
                    break;
            }

            Console.WriteLine();

        } while (opcion != 4);
    }
}
