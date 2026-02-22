
using Colas;

internal class Program
{
    private static void Main(string[] args)
    {
     
        ArbolBinario arbol = new ArbolBinario();
        arbol.Insertar(5);
        arbol.Insertar(30);
        arbol.Insertar(60);
        arbol.Insertar(70);
        arbol.Insertar(20); 
        arbol.Insertar(40);
        arbol.Insertar(80);

        Console.WriteLine("Recorrido InOrden:");
        arbol.InOrden(arbol.raiz);
    }
}