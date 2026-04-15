namespace Program01;

class Program
{
    static void Main(string[] args)
    {
       Console.WriteLine("--- SISTEMA DE REGISTRO DE USUARIO ---");

            // 1. Entrada de Texto (Simple)//
            Console.Write("Por favor, ingresa tu nombre: ");
            string nombre = Console.ReadLine();

            // 2. Entrada de Números (Requiere Conversión)//
            Console.Write("Ingresa tu edad: ");
            string edadTexto = Console.ReadLine();
            int edad = int.Parse(edadTexto); // Convertimos el texto a número entero//

            // 3. Entrada de Decimales (Precios o Medidas)//
            Console.Write("Ingresa tu estatura (ejemplo: 1,75): ");
            double estatura = double.Parse(Console.ReadLine()); // Conversión directa en una línea//

            // 4. Mostrar los resultados procesados//
            Console.WriteLine("\n--- PERFIL CREADO ---");
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Edad el próximo año: " + (edad + 1)); // Operación matemática//
            Console.WriteLine("Estatura: " + estatura + " metros");

            Console.WriteLine("\nPresiona ENTER para salir.");
            Console.ReadLine();
    }

    //Ejercicio 1 : Registro de alumno//
    static void Main(string[] args)
    {
        Console.WriteLine("Ingresa tu nombre");
        string nombre = Console.ReadLine();
        Console.WriteLine("Ingrese se numero de legajo: ");
        string legajoTexto = Console.ReadLine();
        int legajo = int.Parse(legajoTexto); //convertimos el texto a numero//

        Console.WriteLine("Ingrese la nota de su examen final de Programacion II");
        double nota = double.Parse(Console.ReadLine()); // Conversión directa en una línea//

        // 4. Mostrar los resultados procesados//
            Console.WriteLine("\n---ALUMNO REGISTRADO--");
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Legajo: " + legajo);
            Console.WriteLine("Nota de Programacion II: " + nota);

            Console.WriteLine("\nPresiona ENTER para salir.");
            Console.ReadLine();
            Console.ReadKey();
    }

        //Ejercicio 2//
     static void Main(string[] args)
    {
        Console.WriteLine("Ingresa tu nombre");
        string nombre = Console.ReadLine();
        Console.WriteLine("Ingrese se numero de legajo: ");
        string legajoTexto = Console.ReadLine();
        int legajo = int.Parse(legajoTexto); //convertimos el texto a numero//

        Console.WriteLine("Ingrese la nota de su examen final de Programacion II");
        double nota = double.Parse(Console.ReadLine()); // Conversión directa en una línea//

        // 4. Mostrar los resultados procesados//
            Console.WriteLine("\n---ALUMNO REGISTRADO--");
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Legajo: " + legajo);
            Console.WriteLine("Nota de Programacion II: " + nota);

            Console.WriteLine("\nPresiona ENTER para salir.");
            Console.ReadLine();
            Console.ReadKey();
    }
  



}