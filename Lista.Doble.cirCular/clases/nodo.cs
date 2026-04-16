using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clases
{
    public class nodo
    {
        public cancion dato;

        public nodo siguiente;
        public nodo anterior;

        public nodo()
        {
            siguiente = this;
            anterior = this;
        }
    }
}
