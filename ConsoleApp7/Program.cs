using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class Program
    {
        public enum MenuEnum
        {
            Agregar=1,Mostrar,Exportar
        }

        static void Main(string[] args)
        {
            Acciones acc = new Acciones("Josh","ISC");
            Console.WriteLine("welcome");
            acc.Mostrarinfo();
            while (true) 
            {
                switch(Menu())
                {
                    case MenuEnum.Agregar:
                    break;
                    case MenuEnum.Mostrar:
                    break;
                    case MenuEnum.Exportar:
                    break;
                    default:
                        break;
                }

            }
        }

        static MenuEnum Menu()
        {
            Console.WriteLine("1)Agregar");
            Console.WriteLine("2)Mostrar");
            Console.WriteLine("3)Exportar");
            MenuEnum opc = (MenuEnum)Convert.ToInt32(Console.ReadLine());
            return opc;
        }


    }
}
