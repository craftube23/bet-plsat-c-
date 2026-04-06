using System;
using System.Collections.Generic;
using System.Linq;

namespace LigaBetPlay
{
    class Program
    {
        static List<Equipo> liga = new List<Equipo>();

        static void Main(string[] args)
        {
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("=== SIMULADOR LIGA BETPLAY ===");
                Console.WriteLine("1. Registrar Equipo");
                Console.WriteLine("2. Simular Partido (Por Selección)");
                Console.WriteLine("3. Ver Tabla de Posiciones");
                Console.WriteLine("4. Consultas Especiales (LINQ)");
                Console.WriteLine("5. Salir");
                Console.Write("\nSeleccione una opción: ");
                
                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    switch (opcion)
                    {
                        case 1: RegistrarEquipo(); break;
                        case 2: SimularPartido(); break;
                        case 3: MostrarTabla(); break;
                        case 4: ConsultasEspeciales(); break;
                    }
                }
            } while (opcion != 5);
        }

        static void RegistrarEquipo()
        {
            Console.Write("Nombre del nuevo equipo: ");
            string nombre = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(nombre))
            {
                liga.Add(new Equipo(nombre));
                Console.WriteLine("¡Equipo guardado!");
            }
            Console.ReadKey();
        }

        static void SimularPartido()
        {
            if (liga.Count < 2)
            {
                Console.WriteLine("Error: Se requieren al menos 2 equipos registrados.");
                Console.ReadKey();
                return;
            }

            // Mostramos la lista con números para evitar errores de escritura
            Console.WriteLine("\n--- Seleccione los Equipos ---");
            for (int i = 0; i < liga.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {liga[i].Nombre}");
            }

            try {
                Console.Write("\nNúmero del Equipo Local: ");
                int indexLocal = int.Parse(Console.ReadLine()) - 1;
                
                Console.Write("Número del Equipo Visitante: ");
                int indexVisitante = int.Parse(Console.ReadLine()) - 1;

                // Validamos que los índices existan y no sean el mismo equipo
                if (indexLocal >= 0 && indexLocal < liga.Count && 
                    indexVisitante >= 0 && indexVisitante < liga.Count && 
                    indexLocal != indexVisitante)
                {
                    Equipo local = liga[indexLocal];
                    Equipo visitante = liga[indexVisitante];

                    Console.Write($"Goles de {local.Nombre}: ");
                    int gL = int.Parse(Console.ReadLine());
                    Console.Write($"Goles de {visitante.Nombre}: ");
                    int gV = int.Parse(Console.ReadLine());

                    local.RegistrarResultado(gL, gV);
                    visitante.RegistrarResultado(gV, gL);

                    Console.WriteLine("\n¡Resultado guardado y estadísticas actualizadas!");
                }
                else
                {
                    Console.WriteLine("Error: Selección inválida o eligió el mismo equipo.");
                }
            }
            catch {
                Console.WriteLine("Error: Por favor ingrese solo números.");
            }
            Console.ReadKey();
        }

        static void MostrarTabla()
        {
            Console.WriteLine("\n{0,-15} | {1,-2} | {2,-2} | {3,-2} | {4,-2} | {5,-3} | {6,-3} | {7,-3} | {8,-3}", 
                "EQUIPO", "PJ", "PG", "PE", "PP", "GF", "GC", "DG", "PTS");
            Console.WriteLine(new string('-', 65));

            var tabla = liga.OrderByDescending(e => e.Puntos)
                            .ThenByDescending(e => e.DifGoles)
                            .ToList();

            foreach (var e in tabla)
            {
                Console.WriteLine("{0,-15} | {1,-2} | {2,-2} | {3,-2} | {4,-2} | {5,-3} | {6,-3} | {7,-3} | {8,-3}", 
                    e.Nombre, e.PJ, e.PG, e.PE, e.PP, e.GF, e.GC, e.DifGoles, e.Puntos);
            }
            Console.ReadKey();
        }

        static void ConsultasEspeciales()
        {
            if (liga.Count == 0) return;
            Console.WriteLine("\n--- CONSULTAS LINQ ---");
            
            var lider = liga.OrderByDescending(e => e.Puntos).First();
            Console.WriteLine($"Líder actual: {lider.Nombre}");

            var masGoles = liga.OrderByDescending(e => e.GF).First();
            Console.WriteLine($"Equipo más goleador: {masGoles.Nombre} ({masGoles.GF})");

            var invictos = liga.Where(e => e.PP == 0).ToList();
            Console.WriteLine($"Equipos invictos: {invictos.Count}");
            
            Console.ReadKey();
        }
    }
}