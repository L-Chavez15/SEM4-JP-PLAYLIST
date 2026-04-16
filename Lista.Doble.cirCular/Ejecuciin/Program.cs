using clases;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejecuciin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int op = 0;
            Listadoblecircular ldc = new Listadoblecircular();
            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("---MUSICA---");
                Console.ResetColor();
                Console.WriteLine("1.Insertar Cancion al final");
                Console.WriteLine("2.Insertar Cancion al Inicio");
                Console.WriteLine("3.Mostrar ");
                Console.WriteLine("4.Buscar Musica");
                Console.WriteLine("5.Eliminar Musica");
                Console.WriteLine("0.Salir");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write("INGRESE UNA OPCION: ");
                Console.ResetColor();
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 0:
                        Console.WriteLine("CHAU");
                        break;
                    case 1:
                        cancion c = new cancion();
                        Console.Write("INGRESE EL NOMBRE DE LA CANCION: ");
                        c.Nombre = Console.ReadLine();
                        Console.Write("INGRESE EL NOMBRE DEL ARTISTA: ");
                        c.Artista = Console.ReadLine();
                        Console.Write("INGRESE EL AÑO DE LANZAMIENTO: ");
                        c.Lanzamiento = int.Parse(Console.ReadLine());
                        Console.Write("INGRESE EL NOMBRE DEL ALBUM: ");
                        c.Album = Console.ReadLine();
                        ldc.ingresarfinal(c);
                        break;
                     case 2:
                        cancion d = new cancion();
                        Console.Write("INGRESE EL NOMBRE DE LA CANCION: ");
                        d.Nombre = Console.ReadLine();
                        Console.Write("INGRESE EL NOMBRE DEL ARTISTA: ");
                        d.Artista = Console.ReadLine();
                        Console.Write("INGRESE EL AÑO DE LANZAMIENTO: ");
                        d.Lanzamiento = int.Parse(Console.ReadLine());
                        Console.Write("INGRESE EL NOMBRE DEL ALBUM: ");
                        d.Album = Console.ReadLine();
                        ldc.ingresarInicio(d);
                        break;
                    case 3:
                        ldc.Mostrar();
                        break;
                    case 4:
                        string art;
                        Console.WriteLine("INGRESE EL NOMBRE DEL ARTISTA: ");
                        art = Console.ReadLine();
                        ldc.BuscarArtista(art);
                        break;
                }
                Console.ReadKey();
            }
            while (op != 0);
        }
    }
}
