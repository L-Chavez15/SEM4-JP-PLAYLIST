using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace clases
{
    public class cancion
    {
        public string Nombre;
        public int Lanzamiento;
        public string Artista;
        public string Album;

        public cancion()
        {
        }

        public cancion (string nombre, int lanzamiento, string artista, string album) 
        {
            Nombre = nombre;
            Lanzamiento = lanzamiento;
            Artista = artista;
            Album = album;
        }
        public override string ToString()
        {
            Console.WriteLine("---------------------");
            return $"Cancion: {Nombre}\n" +
               $"Año: {Lanzamiento}\n" +
               $"Artista: {Artista}\n" +
               $"Album: {Album}";
        }
    }
}
