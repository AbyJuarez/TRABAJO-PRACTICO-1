namespace Programa06;

class Program
{
    static void Main(string[] args)
    {
        // --- CONSTANTES DE IDENTIDAD Y REGLAS ---
        const string NOMBRE_APP = "GameMaster Pro";
        const string VERSION = "v1.0.2";
        const int EDAD_MINIMA = 18;

        Console.WriteLine("=== " + NOMBRE_APP + " (" + VERSION + ") ===");
        Console.WriteLine("Cargando reglas del sistema...");
        Console.WriteLine("Restricción: Prohibida la venta a menores de " + EDAD_MINIMA + " años.");

        // Intento de uso con constantes (sin estructuras de control)
        const int EDAD_CLIENTE = 20;
        const bool PUEDE_INGRESAR = EDAD_CLIENTE >= EDAD_MINIMA; // expresión booleana

        Console.WriteLine("\nVerificando cliente de " + EDAD_CLIENTE + " años...");
        Console.WriteLine("Edad mínima: " + EDAD_MINIMA);
        Console.WriteLine("Acceso permitido (valor bool constante): " + PUEDE_INGRESAR);

        // Mostrar constantes para reforzar concepto
        Console.WriteLine("Constante NOMBRE_APP = " + NOMBRE_APP);
        Console.WriteLine("Constante VERSION = " + VERSION);

        Console.ReadLine();

    }

    //Ejercicio 1/
    static void Main(string[] args)
    {
        const string NOMBRE_APP = "ShopAccs";
        const string VERSION = "v2.1.0";
        const int EDAD_MINIMA = 18;

        Console.WriteLine("=== " + NOMBRE_APP + " (" + VERSION + ") ===");
        Console.WriteLine("Cargando sistema de ventas...");
        Console.WriteLine("Restricción: Solo mayores de " + EDAD_MINIMA + " años.");

        const int EDAD_CLIENTE = 16;
        const bool PUEDE_COMPRAR = EDAD_CLIENTE >= EDAD_MINIMA;

        Console.WriteLine("\nCliente con edad: " + EDAD_CLIENTE);
        Console.WriteLine("¿Puede comprar?: " + PUEDE_COMPRAR);

        Console.WriteLine("Constante APP = " + NOMBRE_APP);
        Console.WriteLine("Constante VERSION = " + VERSION);
    }

    //Ejercicio2//
    static void Main(string[] args)
    {
        const string Nombre_app = "Farmacity";
        const string version = " v3.2.0";
        const int edad_minima = 18;
        
        Console.WriteLine("===" + Nombre_app + " ("+ version +") ===");
        Console.WriteLine("Cargando Sistema de Ventas");
        Console.WriteLine("Restriccion: Solo mayores de" + edad_minima + " años." );

        const int edad_cliente = 18;
        const bool puede_comprar = edad_cliente >= edad_minima;

        Console.WriteLine("Constante APP = " + Nombre_app);
        Console.WriteLine("Constante Version = " + version);
    }
}