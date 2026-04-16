using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using clases;

namespace clases
{
    public class Listadoblecircular
    {
        public nodo primero;
        public void ingresarfinal(cancion c)
        {
            nodo nuevo = new nodo();
            nuevo.dato = c;
            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {//lista circular, el siguiente del ultimo es el primero y el anterior del primero es el ultimo
               nodo ultimo = primero.anterior;
               ultimo.siguiente = nuevo;
               nuevo.anterior = ultimo;
               nuevo.siguiente = primero;
               primero.anterior = nuevo;
            }
        }
        public void ingresarInicio(cancion d) 
        {
            nodo nuevo = new nodo();
            nuevo.dato = d;
            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {//lista circular, el siguiente del ultimo es el primero y el anterior del primero es el ultimo
                nodo ultimo = primero.anterior;
                ultimo.siguiente = nuevo;
                nuevo.anterior = ultimo;
                nuevo.siguiente = primero;
                primero.anterior = nuevo;
                primero = nuevo;
            }
        }
        public void Mostrar()
        {
            nodo temp=primero;
            do
            {
                Console.WriteLine(temp.dato);
                temp = temp.siguiente;
            }
            while (temp!=primero);
        }
        public void BuscarArtista(string artista)
        {
            nodo temporal = primero;
            do
            {
                if (temporal.dato.Artista.ToLower()==artista.ToLower())
                {
                    Console.WriteLine("dato encontrado"+ temporal.dato);
                }
                temporal = temporal.siguiente;
            }
            while (temporal!=primero);
        }
    }
}
