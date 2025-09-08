using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class Acciones
    {
        private List<string> listnombres = new List<string>();

        public Acciones(string nombre, string carrera)
        {
            Nombre = nombre;
            Carrera = carrera;
        }

        public string Nombre { get; set; }

        public string Carrera { get; set; }

        public void Mostrarinfo()
        {
            Console.WriteLine($"Tu nombre{Nombre}");
            Console.WriteLine($"Tu carrera{Carrera}");
        }
        public void AgregarElemento()
        {
            Console.WriteLine("Dame nombre");
        string nombre = Console.ReadLine();
            listnombres.Add(nombre);
        }

        public void Mostrar()
        {
            foreach (var item in listnombres)
            {
                Console.WriteLine(item);
            }
        }
    }
}
