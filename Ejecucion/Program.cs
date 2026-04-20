using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Ejecucion
{
    public class Program
    {
        static void Main(string[] args)
        {
            Pilas pl = new Pilas();
            int op;
            do
            {
                Console.Clear();
                Console.WriteLine("................MENU DE OPCIONES............");
                Console.WriteLine("1. Apilar Libro");
                Console.WriteLine("2. Desapilar Libro");
                Console.WriteLine("0. Salir");
                Console.WriteLine("Ingrese una opcion");
                op=int.Parse(Console.ReadLine());

                switch(op)
                {
                    case 0 :
                        Console.WriteLine("Saliendo . . . ");
                        break;
                    case 1 :
                        Libro l = new Libro();
                        Console.WriteLine(" Ingrese un título : ");
                        l.titulo = Console.ReadLine();

                        Console.WriteLine("Ingrese Autor : ");
                        l.autor = Console.ReadLine();

                        Console.WriteLine("Ingrese Año : ");
                        l.anio = int.Parse(Console.ReadLine());

                        Console.WriteLine("Ingrese Número de Páginas : ");
                        l.nrPag = int.Parse(Console.ReadLine());

                        pl.Apilar(l);
                        Console.WriteLine("Libro Registrado Correctamente ✔ ");
                        break;
                    case 2:
                        Libro l2 = pl.Desapilar();
                        if(l2 != null)
                        {
                            Console.WriteLine(l2);
                        }
                        else
                        {
                            Console.WriteLine("Pila vacía . . .");
                        }
                        break;
                }
                Console.ReadKey();
            } while (op != 0);
        }
    }
}
