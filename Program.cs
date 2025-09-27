using ListaGenerica;

internal class Program
{

    private static void Main(string[] args)
    {
        var list = new ListaNodo();
        list.LitaVacia();
        list.agregarNodo(1);
        list.agregarNodo(3);
        list.agregarNodo(2);
        list.agregarNodo(4);
        list.Listar();
        list.Sustituir(3, 6);
        Console.WriteLine();
        list.Listar();
        Console.WriteLine();
        Console.WriteLine($"Tamaño de la lista: {list.TamañoNodo()}");

        /* List<T> En .Net es una alternativa de Java de ArrayList<T>. Esto significa que esto es envoltura de matriz.
         * Así que se asgina en la memoria como un bloque de datos contiguos. Si el tamaño de los datos asginados supera los 8500 bytes,
         * se moverá a Large Object Heap. Depenmdiendo el tamaño, si el tamaño es 85000 bytes, esto proporciona una representación muy 
         * compacta y de acceso rápido en la memoria 
         */
        List<Object> lista = new List<Object>();

        /* LinkedList<T> es una coleccion basada en puntero de nodo.
         * En .Net esta en implementacion doblemente enlazada
         * esto significa que los elementos anteriores / siguientes tienen un enlace en el elemento actual.
         * Los datos ser pueden ubicar en diferntes lugares de la ram. Tambíen habrá más memoria utilizada para LinkedList<T>
         * que para List<T> p Array
         */
        //Nodos enlasados
        LinkedList<String> nodos = new LinkedList<String>();
        
    }
}