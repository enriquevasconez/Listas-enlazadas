using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaGenerica
{
    public class ListaNodo
    {
        private Nodo? primero;
        private int tamaño;
        
        //Constructor
        public ListaNodo()
        {
            primero = null;
            tamaño = 0;
        }

        public void agregarNodo(int dato)
        {
            Nodo nuevo = new Nodo(dato);// agrega el  nodo
            Nodo? valor1, valor2;
            if (primero == null)
            {
                primero = nuevo;
                nuevo.siguiente = null;
            }
            else
            {
                valor1 = primero;
                while (valor1 != null)
                {
                    valor2 = valor1.siguiente;
                    //Condicion qu3e verifica si el numero entrante debe ir de primero
                    if (nuevo.dato <= valor1.dato)
                    {
                        nuevo.siguiente = primero;
                        primero = nuevo;
                        break;
                    } else
                    {
                        //Condicion para saer si el nuevo entrante degbe ir último
                        if (nuevo.dato > valor1.dato && valor2 == null)
                        {
                            valor1.siguiente = nuevo;
                            nuevo.siguiente = null;
                            break;
                        } else
                        {
                            //Condicion que verifica si el numero entrante debe de ir en medio de otro nodo
                            if (valor1.dato < nuevo.dato && valor2.dato >= nuevo.dato)
                            {
                                valor1.siguiente = nuevo;
                                nuevo.siguiente = valor2;
                                break;
                            } else
                            {
                                valor1 = valor1.siguiente;
                            }
                        }
                    }
                }
            }
            tamaño++;
        }

        public void LitaVacia()
        {
            if (primero == null)
            {
                Console.WriteLine("La lista está vacía");
            } else
            {
                Console.WriteLine("La lista tiene datos");
            }
        }

        public void Listar()
        {
            Nodo actual = primero;

            while (actual != null)
            {
                Console.Write($"[{actual.dato}]->");
                actual = actual.siguiente;
            }
        }
        
        
        public void BorrarPrimerNodo()
        {
            primero = primero.siguiente;//Elimina primer nodo

        }

        public void BorrarUltimoNodo()
        {
            Nodo anterior = primero;
            Nodo actual = primero;
            while (actual.siguiente !=null)
            {
                anterior = actual;
                actual = actual.siguiente;
            }
            anterior.siguiente = null;
        }

        public void BorrarPosicionNodo(int p)
        {
            Nodo anterior = primero;
            Nodo actual = primero;
            int dato = 0;
            if (p > 0)
            {
                while (dato != p && actual.siguiente !=null)
                {
                    anterior = actual;
                    actual = actual.siguiente;
                    dato++;
                }
                anterior.siguiente = actual.siguiente;
            }
        }

        public Nodo Buscar(int n)
        {
            Nodo p = primero;
            if(p == null)
            {
                Console.WriteLine("La lista no tiene datos");
            } else
            {
                while (p.siguiente !=null || p.siguiente ==null)
                {
                    if (p.dato == n)
                    {
                        return p;
                    } else
                    {
                        if (p.siguiente ==null)
                        {
                            return null;
                        }
                    }
                    p = p.siguiente;
                }
            }
            return null;
        }

        public void Sustituir(int orig, int nuevo)
        {
            Nodo pos = Buscar(orig);
            if (pos != null || pos ==null)
            {
                pos.dato = nuevo;
            }
        }

        public int TamañoNodo()
        {
            return tamaño;
        }
    }
}
