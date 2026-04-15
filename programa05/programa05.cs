namespace Programa05;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- BLOQUE 4: VALORES LÓGICOS (SÍ / NO) ---");

            // Booleano (bool) - Solo true o false
            bool cursoCompletado = true;

            Console.WriteLine("6. TIPO LÓGICO (bool):");
            Console.WriteLine("   Solo puede ser 'true' o 'false'.");
            Console.WriteLine("   ¿El curso está completado?: " + cursoCompletado);

            Console.WriteLine("\nPresiona ENTER para cerrar.");

    }

    //ejercicio 1//
    static void Main(string[] args)
    {
        Console.WriteLine("--- BLOQUE 4: VALORES LÓGICOS (SÍ / NO) ---");

        bool pagoRealizado = false;

        Console.WriteLine("6. TIPO LÓGICO (bool):");
        Console.WriteLine("   Indica si un pago fue realizado.");
        Console.WriteLine("   ¿Pago realizado?: " + pagoRealizado);

        Console.WriteLine("\nPresiona ENTER para cerrar.");
    }

    //ejercicio2//
    static void Main(string[] args)
    {
        Console.WriteLine("--- BLOQUE 4: VALORES LÓGICOS (SÍ / NO) ---");

        bool puertaAbierta = true;

        Console.WriteLine("6. TIPO LÓGICO (bool):");
        Console.WriteLine("   Indica si una puerta está abierta.");
        Console.WriteLine("   ¿Puerta abierta?: " + puertaAbierta);

        Console.WriteLine("\nPresiona ENTER para cerrar.");
        Console.ReadLine();
    }

    //ejercicio3//
    static void Main(string[] args)
    {
        Console.WriteLine("---Bloque 4: Valores Logicos (si/no)");
        bool examenAprobado = true;
        Console.WriteLine("6. ¿Examen aprobado?: " + examenAprobado);
        Console.WriteLine("\nPresiona ENTER para cerrar");
        Console.ReadLine();
    }

    //ejercicio4//
    static void Main(string[] args)
    {
        Console.WriteLine("---Bloque 4: Valores Logicos (si/no)");
        bool usuarioLogueado = true;
        Console.WriteLine("5. ¿Usuario logueado?: " + usuarioLogueado);
        Console.WriteLine("\nPresiona ENTER para cerrar\n");
    }

    //Ejercicio5//
    static void Main(string [] args)
    {
        Console.WriteLine("---Bloque 4: Valores Logicos (si/no)");
        bool luzEncendida = false;
        Console.WriteLine("4. ¿La luz está encendida?: " + luzEncendida);
        Console.WriteLine("\nPresiona ENTER para cerrar\n");
        Console.ReadLine();
    }
}
