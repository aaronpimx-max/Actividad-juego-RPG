using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp56
{
    internal class Juego_RPG
    {
     public abstract class Personaje
     {
        private string nombre;

        public string Nombre
        {
            get 
            {
             return nombre; 
            }
            set 
            {
                if (!string.IsNullOrWhiteSpace(value))
                    nombre = value;
                else
                    nombre = "Héroe Genérico";
            }
        }
        public Personaje(string nombre)
        {
            Nombre = nombre;
        }
        public abstract string Atacar();
     }
     public class Guerrero : Personaje
     {
        public string TipoArma { get; set; }
        public Guerrero(string nombre, string tipoArma) : base(nombre)
        {
            TipoArma = tipoArma;
        }
        public override string Atacar()
        {
            return $"{Nombre} el Guerrero arremete con su {TipoArma} infligiendo 100 pntos de daño.";
        }
     }
        public class Curandero : Personaje
        {
            public string Elementocuracional { get; set; }
            public Curandero(string nombre, string elementocuracional) : base(nombre)
            {
                Elementocuracional = elementocuracional;
            }
            public override string Atacar()
            {
                return $"{Nombre} el Curandero le lanza una {Elementocuracional} y restaura 50 ptos de salud a su aliado guerrero.";
            }
        }
    }
}
