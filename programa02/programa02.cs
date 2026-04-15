namespace Programa02;

class Program
{
    static void Main(string[] args)
    {
            Console.WriteLine("--- BLOQUE 1: NÚMEROS ENTEROS ---");

            // Declaración de un entero//
            int edad = 28;

            Console.WriteLine("1. TIPO ENTERO (int):");
            Console.WriteLine("   Para números sin decimales, como edad o cantidad.");
            Console.WriteLine("   Valor guardado: " + edad);

            Console.WriteLine("\nPresiona ENTER para cerrar.");
            Console.ReadLine();

    }

    //1//
     static void Main(string[] args)
    {
        Console.WriteLine("--- BLOQUE 1: NÚMEROS ENTEROS ---");

        int autos = 5;

        Console.WriteLine("1. TIPO ENTERO (int):");
        Console.WriteLine("   Número de autos en un estacionamiento.");
        Console.WriteLine("   Valor guardado: " + autos);

        Console.WriteLine("\nPresiona ENTER para cerrar.");
        Console.ReadLine();
    }

    //2//
    static void Main(string[] args)
    {
        Console.WriteLine("--- BLOQUE 1: NÚMEROS ENTEROS ---");

        int aprobados = 18;

        Console.WriteLine("1. TIPO ENTERO (int):");
        Console.WriteLine("   Número de estudiantes aprobados.");
        Console.WriteLine("   Valor guardado: " + aprobados);

        Console.WriteLine("\nPresiona ENTER para cerrar.");
        Console.ReadLine();
    }

    //3//
    static void Main(string [] args)
    {
        Console.WriteLine("---BLOQUE DE NUMEROS DECIMALES---");
        Console.WriteLine("TIPO DECIMAL:");
        decimal salario = 15000000;
        Console.WriteLine("Salario mensual de un empleado.");
        Console.WriteLine("Valor guardado: $" + salario);
        Console.WriteLine("\nPresiona ENTER para cerrar");
    }

    //4//

    static void Main(string[] args)
    {
        Console.WriteLine("---Bloque de numeros decimales---");
        Console.WriteLine("TIPO DECIMAL (decimal):");
        decimal totalCompra = 459990;
        Console.WriteLine("Total a pagar en una compra.");
        Console.WriteLine("Valor guardado: $" + totalCompra);
        Console.WriteLine("\nPresiona ENTER para cerrar");
    }
    
    //5//
    static void Main(string[] args)
    {
        Console.WriteLine("--Bloque de numeros de tipo double");
        Console.WriteLine("TIPO DOUBLE (double):");
        double altura = 1.78;
        Console.WriteLine("Altura de una persona en metros.");
        Console.WriteLine("Valor guardado: " + altura + " m");
        Console.WriteLine("\nPresiona ENTER para cerrar");
    }
}