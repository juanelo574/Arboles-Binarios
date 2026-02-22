using System;
using System.Collections.Generic;
using System.Text;

namespace Colas
{
    internal class ArbolBinario
    {
        public Nodo raiz;
        public ArbolBinario()
        {
            raiz = null;
        }

        public void Insertar(int valor)
        {
           raiz = InsertarRecursivo(raiz, valor);

        }

        private Nodo InsertarRecursivo(Nodo nodo, int valor)
        {
            if (nodo == null)
            {
                return new Nodo(valor);
            }
            if (valor < nodo.Valor)
            {
                nodo.izquierdo = InsertarRecursivo(nodo.izquierdo, valor);
            }
            else if (valor > nodo.Valor)
            {
                nodo.derecho = InsertarRecursivo(nodo.derecho, valor);
            }
            return nodo;
        }
        public void InOrden(Nodo nodo)
        {
            if(nodo != null)
            {
                InOrden(nodo.izquierdo);
                Console.Write(nodo.Valor + " ");
                InOrden(nodo.derecho);
            }
        }

    }
}
