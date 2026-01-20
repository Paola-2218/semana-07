using System;
using System.Collections.Generic;

namespace Pilas_Ejercicios
{
    class Program
    {
        private static readonly Stack<int> torreA = new Stack<int>();
        private static readonly Stack<int> torreB = new Stack<int>();
        private static readonly Stack<int> torreC = new Stack<int>();
        private static int contadorMovimientos;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "Ejercicios con Pilas - Paréntesis y Torres de Hanoi";

            while (true)
            {
                Console.Clear();
                Console.WriteLine("╔════════════════════════════════════╗");
                Console.WriteLine("║     EJERCICIOS CON PILAS (C#)      ║");
                Console.WriteLine("╠════════════════════════════════════╣");
                Console.WriteLine("║ 1. Verificar paréntesis balanceados║");
                Console.WriteLine("║ 2. Torres de Hanoi                 ║");
                Console.WriteLine("║ 0. Salir                           ║");
                Console.WriteLine("╚════════════════════════════════════╝");
                Console.Write("\nOpción → ");

                string? opcion = Console.ReadLine();
                opcion = opcion?.Trim() ?? "";

                if (opcion == "0" || opcion == "salir")
                {
                    Console.WriteLine("\n¡Hasta luego!\n");
                    break;
                }

                switch (opcion)
                {
                    case "1":
                        EjercicioParentesisBalanceados();
                        break;

                    case "2":
                        EjercicioTorresDeHanoi();
                        break;

                    default:
                        Console.WriteLine("\nOpción no válida.");
                        break;
                }

                Console.WriteLine("\nPresiona ENTER para volver al menú...");
                Console.ReadLine();
            }
        }

        // ────────────────────────────────────────────────
        // EJERCICIO 1: Verificación de paréntesis balanceados
        // ────────────────────────────────────────────────
        static void EjercicioParentesisBalanceados()
        {
            Console.Clear();
            Console.WriteLine("=== 1. VERIFICACIÓN DE PARÉNTESIS BALANCEADOS ===\n");
            Console.WriteLine("Ejemplos automáticos:\n");

            string[] pruebas = new string[]
            {
                "{7 + (8 * 5) - [(9 - 7) + (4 + 1)]}",
                "([{}])",
                "{(})",
                "((())",
                "{[()}]",
                "5 + (3 * 2) - {4 / [2 + 1]}",
                ""
            };

            foreach (string expr in pruebas)
            {
                Console.WriteLine($"  {expr,-45} → {(EstaBalanceada(expr) ? "Balanceada" : "NO balanceada")}");
            }

            Console.WriteLine("\n───────────────────────────────────────────────");
            Console.WriteLine("Ingresa tu propia expresión (ENTER para volver):");

            string? entrada = Console.ReadLine();
            entrada = entrada?.Trim();

            if (!string.IsNullOrWhiteSpace(entrada))
            {
                bool resultado = EstaBalanceada(entrada!);
                Console.WriteLine($"\nResultado: {(resultado ? "Fórmula balanceada" : "Fórmula NO balanceada")}");
            }
        }

        static bool EstaBalanceada(string expresion)
        {
            var pila = new Stack<char>();
            var pares = new Dictionary<char, char>
            {
                { ')', '(' },
                { '}', '{' },
                { ']', '[' }
            };

            foreach (char c in expresion)
            {
                if (c == '(' || c == '{' || c == '[')
                {
                    pila.Push(c);
                }
                else if (pares.TryGetValue(c, out char apertura))
                {
                    if (pila.Count == 0 || pila.Pop() != apertura)
                        return false;
                }
            }

            return pila.Count == 0;
        }

        // ────────────────────────────────────────────────
        // EJERCICIO 2: TORRES DE HANOI
        // ────────────────────────────────────────────────
        static void EjercicioTorresDeHanoi()
        {
            Console.Clear();
            Console.WriteLine("=== 2. TORRES DE HANOI ===\n");

            Console.Write("Número de discos (recomendado 3–6): ");
            string? linea = Console.ReadLine();
            if (!int.TryParse(linea, out int n) || n < 1 || n > 10)
            {
                n = 3;
                Console.WriteLine("Usando 3 discos por defecto.");
            }

            torreA.Clear();
            torreB.Clear();
            torreC.Clear();
            contadorMovimientos = 0;

            for (int i = n; i >= 1; i--)
                torreA.Push(i);

            Console.WriteLine($"\nResolviendo con {n} discos...");
            Console.WriteLine("Estado inicial:");
            MostrarTorres("A", "B", "C");

            MoverDiscos(n, torreA, torreC, torreB, "A", "C", "B");

            Console.WriteLine($"\n¡Completado! Total movimientos: {contadorMovimientos}");
            Console.WriteLine("Estado final:");
            MostrarTorres("A", "B", "C");
        }

        static void MoverDiscos(int n, Stack<int> origen, Stack<int> destino, Stack<int> auxiliar,
                                string nomO, string nomD, string nomA)
        {
            if (n == 0) return;

            if (n == 1)
            {
                int disco = origen.Pop();
                destino.Push(disco);
                contadorMovimientos++;
                Console.WriteLine($"Mov {contadorMovimientos,3}: Disco {disco}  {nomO} → {nomD}");
                MostrarTorres(nomO, nomA, nomD);
                return;
            }

            MoverDiscos(n - 1, origen, auxiliar, destino, nomO, nomA, nomD);
            MoverDiscos(1, origen, destino, auxiliar, nomO, nomD, nomA);
            MoverDiscos(n - 1, auxiliar, destino, origen, nomA, nomD, nomO);
        }

        static void MostrarTorres(string nomA, string nomB, string nomC)
        {
            Console.WriteLine($"  {nomA,-6}: {Formato(torreA)}");
            Console.WriteLine($"  {nomB,-6}: {Formato(torreB)}");
            Console.WriteLine($"  {nomC,-6}: {Formato(torreC)}");
            Console.WriteLine(new string('-', 38));
        }

        static string Formato(Stack<int> torre)
        {
            if (torre.Count == 0) return "[vacía]";
            var lista = new List<int>(torre);
            lista.Reverse();
            return string.Join(" ", lista);
        }
    }
}