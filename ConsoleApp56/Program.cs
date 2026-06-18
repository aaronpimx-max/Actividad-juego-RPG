using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleApp56.Juego_RPG;

namespace ConsoleApp56
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Personaje> equipo = new List<Personaje>();

            equipo.Add(new Guerrero("Thorin", "Hacha de batalla"));
            equipo.Add(new Curandero("Gandalf", "Poción de curación dorada"));
            equipo.Add(new Guerrero("Aragorn", "Espada Mandoble"));

            Console.WriteLine("========================================");
            Console.WriteLine("    BITÁCORA DE BATALLA - TURNO 1       ");
            Console.WriteLine("========================================");

            foreach (Personaje integrante in equipo)
            {
                string resultadoAccion = integrante.Atacar();

                Console.WriteLine($"[ACCIÓN]: {resultadoAccion}");
            }
            Console.WriteLine("========================================");
            Console.WriteLine("    Fin del turno. ¡Equipo victorioso!  ");
            Console.WriteLine("========================================");

            Console.ReadLine();
        }
    }
}
