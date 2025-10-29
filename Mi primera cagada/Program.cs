namespace Miprimeracagada
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hola, Mundo!");
            Console.Write("Presiona cualquier tecla para salir...");
            Console.WriteLine("\tHola, Mundo!");
            Console.WriteLine("\aHola, Mundo!");
            Console.WriteLine("\aHola, Mundo!");
            Console.WriteLine("\nHola, Mundo!");
            Console.WriteLine("\rHola, Mundo!");
            Console.WriteLine("\\Hola, Mundo!");
            Console.WriteLine("\fHola, Mundo!");
            Console.WriteLine("\vHola, Mundo!");
            Console.WriteLine("\'Hola, Mundo!");
            Console.WriteLine("\"Hola, Mundo!");

            // ===============================
            // DECLARACIÓN DE VARIABLES
            // ===============================
            Console.WriteLine("\n--- Declaración de variables ---");

            // Enteros
            byte b = 255;                 // 0 a 255
            sbyte sb = -128;              // -128 a 127
            short s = -32000;             // Entero corto
            ushort us = 65000;            // Entero corto sin signo
            int x = 5;                    // Entero común
            uint ux = 10;                 // Entero sin signo
            long l = 10000000000;         // Entero largo
            ulong ul = 99999999999;       // Entero largo sin signo

            // Decimales
            float f = 3.14f;              // Menor precisión
            double d = 3.1415926535;      // Precisión media
            decimal m = 3.14159265358979323846m; // Alta precisión (para dinero)

            // Caracter y texto
            char c = 'A';                 // Un solo carácter
            string texto = "Hola C#";     // Cadena de caracteres

            // Booleanos
            bool verdad = true;
            bool falso = false;

            // Otros tipos
            object o = "Puedo contener cualquier tipo";  // Tipo base de todos
            dynamic dyn = 100;                           // Se evalúa en tiempo de ejecución
            var inferido = "Tipo inferido automáticamente"; // C# infiere que es string

            // Mostrar resultados
            Console.WriteLine($"byte: {b}, sbyte: {sb}, short: {s}, ushort: {us}");
            Console.WriteLine($"int: {x}, uint: {ux}, long: {l}, ulong: {ul}");
            Console.WriteLine($"float: {f}, double: {d}, decimal: {m}");
            Console.WriteLine($"char: {c}, string: {texto}");
            Console.WriteLine($"bool verdadero: {verdad}, bool falso: {falso}");
            Console.WriteLine($"object: {o}, dynamic: {dyn}, var: {inferido}");

            // ===============================
            // OPERACIONES ARITMÉTICAS
            // ===============================
            Console.WriteLine("\n--- Operaciones aritméticas ---");

            int a = 10;
            int b2 = 3;

            Console.WriteLine($"Suma: {a} + {b2} = {a + b2}");
            Console.WriteLine($"Resta: {a} - {b2} = {a - b2}");
            Console.WriteLine($"Multiplicación: {a} * {b2} = {a * b2}");
            Console.WriteLine($"División: {a} / {b2} = {a / b2}");
            Console.WriteLine($"Módulo (resto): {a} % {b2} = {a % b2}");

            // Operadores de asignación compuesta
            a += 5;  // a = a + 5
            Console.WriteLine($"a += 5 → {a}");
            a -= 2;  // a = a - 2
            Console.WriteLine($"a -= 2 → {a}");
            a *= 2;  // a = a * 2
            Console.WriteLine($"a *= 2 → {a}");
            a /= 3;  // a = a / 3
            Console.WriteLine($"a /= 3 → {a}");
            a %= 4;  // a = a % 4
            Console.WriteLine($"a %= 4 → {a}");

            // Incremento y decremento
            int contador = 0;
            Console.WriteLine($"contador = {contador}");
            contador++;  // Incrementa en 1
            Console.WriteLine($"contador++ → {contador}");
            contador--;  // Decrementa en 1
            Console.WriteLine($"contador-- → {contador}");

            // Operaciones con números decimales
            double num1 = 7.5, num2 = 2.3;
            Console.WriteLine($"Suma decimal: {num1 + num2}");
            Console.WriteLine($"Resta decimal: {num1 - num2}");
            Console.WriteLine($"Multiplicación decimal: {num1 * num2}");
            Console.WriteLine($"División decimal: {num1 / num2}");

            // Uso de Math (clase matemática)
            Console.WriteLine("\n--- Métodos de la clase Math ---");
            Console.WriteLine($"Potencia (2^3): {Math.Pow(2, 3)}");
            Console.WriteLine($"Raíz cuadrada (9): {Math.Sqrt(9)}");
            Console.WriteLine($"Valor absoluto (-10): {Math.Abs(-10)}");
            Console.WriteLine($"Redondeo de 3.7: {Math.Round(3.7)}");
            Console.WriteLine($"Número máximo entre 8 y 12: {Math.Max(8, 12)}");
            Console.WriteLine($"Número mínimo entre 8 y 12: {Math.Min(8, 12)}");

            // ===============================
            // ESTRUCTURA CONDICIONAL
            // ===============================
            Console.WriteLine("\n--- Estructura condicional ---");

            int y = 10;
            if (x > y)
            {
                Console.WriteLine("x es mayor que y");
            }
            else
            {
                Console.WriteLine("x no es mayor que y");
            }

            // ===============================
            // BUCLE FOR
            // ===============================
            Console.WriteLine("\n--- Bucle for ---");

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Iteración número: " + i);
            }

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
