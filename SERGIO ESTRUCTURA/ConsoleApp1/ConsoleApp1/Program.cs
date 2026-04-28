using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            ListaEnlazadaS listaCar = new ListaEnlazadaS();

            // 1. Solicitar 7 elementos
            // Como AgregaDosCarros inserta 2 a la vez, pediremos 3 pares (6 carros) 
            // y un séptimo carro por separado.

            Console.WriteLine("=== REGISTRO DE VEHÍCULOS ===");

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"\n--- Par de carros #{i} ---");

                // Datos Carro 1 (se irá al inicio)
                Console.WriteLine("Carro A (se inserta al inicio):");
                Console.Write("  Marca: ");
                string m1 = Console.ReadLine();
                Console.Write("  Cant. Puertas: ");
                int p1 = int.Parse(Console.ReadLine());
                Console.Write("  CC Motor: ");
                double cc1 = double.Parse(Console.ReadLine());

                // Datos Carro 2 (se irá al final)
                Console.WriteLine("Carro B (se inserta al final):");
                Console.Write("  Marca: ");
                string m2 = Console.ReadLine();
                Console.Write("  Cant. Puertas: ");
                int p2 = int.Parse(Console.ReadLine());
                Console.Write("  CC Motor: ");
                double cc2 = double.Parse(Console.ReadLine());

                listaCar.AgregaDosCarros(m1, p1, cc1, m2, p2, cc2);
            }

            // Para completar los 7, pediremos uno último manualmente
            Console.WriteLine("\n--- Último carro para completar los 7 ---");
            Console.Write("  Marca: ");
            string m7 = Console.ReadLine();
            Console.Write("  Cant. Puertas: ");
            int p7 = int.Parse(Console.ReadLine());
            Console.Write("  CC Motor: ");
            double cc7 = double.Parse(Console.ReadLine());

            // Lo agregamos al final usando el método auxiliar que ya tenemos en la clase
            // Si no tienes el método público, puedes usar AgregaDosCarros con datos vacíos o crear uno simple.
            listaCar.AgregaDosCarros(m7, p7, cc7, "Temporal", 0, 0);

            Console.Clear(); // Limpia la pantalla para mostrar resultados

            // --- MOSTRAR RESULTADOS ---
            Console.WriteLine("========================================");
            Console.WriteLine("LISTA TOTAL DE CARROS REGISTRADOS:");
            Console.WriteLine(listaCar.ToString());

            // Ejecución de filtros
            Console.WriteLine("\n--- Filtrar por puertas (ejemplo 2 a 4) ---");
            ListaEnlazadaS filtrada = listaCar.ListaSegunPuerta(2, 4);
            Console.WriteLine(filtrada.ToString());

            // Quitar penúltimo
            Console.WriteLine("\n--- Aplicando QuitaPenultimoCarro ---");
            listaCar.QuitaPenultimoCarro();
            Console.WriteLine("Nueva lista:");
            Console.WriteLine(listaCar.ToString());

            Console.WriteLine("\nPresione cualquier tecla para finalizar...");
            Console.ReadKey();
        }
    }
}
