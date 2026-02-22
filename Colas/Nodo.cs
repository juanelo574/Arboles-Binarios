using System;
using System.Collections.Generic;
using System.Text;

namespace Colas
{
    internal class Nodo
    {
        public int Valor { get; set; }
        public Nodo izquierdo;
        public Nodo derecho;
        public Nodo(int valor)
        {
            Valor = valor;
            izquierdo = null;
            derecho = null;

        }
    }
}
