using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Pilas
    {
        Nodo cima = null;
        public void Apilar(Libro d)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = d;

            if(cima == null)
            {
                cima = nuevo;
            }
            else
            {
                nuevo.sig=cima;
                cima = nuevo;
            }
        }
        public Libro Desapilar()
        {
            Libro dato = null;
            if(cima != null)
            {
                dato = cima.dato;
                cima = cima.sig;
            }
            return dato;
        }
    }
}
