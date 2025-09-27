using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaGenerica
{
    public class Nodo
    {
        //Variables y objetos
        public int dato;
        public Nodo? siguiente;

        //Constructor
        public Nodo( int dato)
        {
            this.dato = dato;
            this.siguiente = null;
        }
    }
}
