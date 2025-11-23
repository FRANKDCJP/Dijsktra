using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Grafo
    {
        public Vertice lista_primero = null;
        public int[,] ma;
        public int cantidadVertices= 0;//saber cuantos vertices existen en mi grafo
        public Grafo(int c)
        {
            ma = new int[c, c];
            //insertar los nodos(vertices)
            for (int i = 0; i < c; i++)
            {
                string ciudad;
                Console.Write("Ingrese nombre de la ciudad: ");
                ciudad = Console.ReadLine();

                InsertarVertice(ciudad);
            }
        }

        //1. Lista
        //insertar
        public void InsertarVertice(string v)
        {
            //1. Crear espacio de memoria
            Vertice nuevo = new Vertice();
            nuevo.dato = v;

            //caso 1: lista vacia
            if (lista_primero == null)
            {
                lista_primero = nuevo;
            }
            else
            {
                //caso 2: lista no esta vacia
                //ubicar al ultimo
                Vertice temp = lista_primero;
                while (temp.sig != null)
                {
                    temp = temp.sig;
                }
                //temp=ultimo
                temp.sig = nuevo;
            }
            cantidadVertices++;
        }
        //mostrar
        public void MostrarVertices()
        {
            Vertice temp = lista_primero;
            while (temp != null)
            {
                Console.WriteLine("->" + temp.dato);
                temp = temp.sig;
            }
        }
        //2. Matriz Ady
        public void LlenarMatriz()
        {
            //F|C
            Vertice vi = lista_primero;//inicia vi con el primer vertice de la lista enlazada para recorrer las filas

            for (int i = 0; i < ma.GetLength(0); i++)//recorre toda la fila
            {
                Vertice vj = lista_primero;//inicia vj con el primer vertice de la lista enlazada para recorrer las columnas
                for (int j = 0; j < ma.GetLength(1); j++)//recorre todas las columna de la fila en la que se encuentre
                {
                    Console.Write("Adyaciencia entre " + vi.dato + " y " + vj.dato + ": ");
                    ma[i, j] = int.Parse(Console.ReadLine());//1= existe  arista , entre esa cordenada [i, j] (fila ,columna)
                    vj = vj.sig;//pasamos a la sig columna de la fila
                }
                vi = vi.sig;//pasamos a la siguiente fila
            }
        }
        public void MostrarMatriz()
        {
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    Console.Write(ma[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
        //3. Propias del grafo
        public void CrearGrafo()
        {
            Random r = new Random();
            //i++ <-equivalente-> temp_i=temp_i.sig;
            Vertice temp_i = lista_primero;
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                Vertice temp_j = lista_primero;
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    if (ma[i, j] == 1)
                    {
                        Console.Write("-Ingrese el costo para ir del vertice " + temp_i.dato + " al vertice " + temp_j.dato + ": ");
                        int costo = int.Parse(Console.ReadLine());
                        temp_i.InsertarArista(temp_j, costo);
                    }

                    temp_j = temp_j.sig;
                }
                temp_i = temp_i.sig;
            }
        }
        public void Recorrer(Vertice v)
        {
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine(new string('-', 30));
            Console.WriteLine("Vertice actual: " + v.dato);
            Console.WriteLine(new string('-', 30));
            Console.WriteLine("Rutas: ");
            v.MostrarAristas();
            int op;
            Console.WriteLine("0-> salir");
            Console.Write("Ingrese un opcion: ");
            op = int.Parse(Console.ReadLine());

            if (op!=0)
            {
                Arista temp = v.lista_aristas;
                for (int i = 0; i < (op - 1); i++)
                {
                    temp = temp.sig;
                }
                Recorrer(temp.destino);
            }

            if (op == 0) Console.WriteLine("Saliendo....");
        }
        private Vertice Buscar(string dato)
        {
            Vertice temporal = lista_primero;
            while (temporal != null)
            {
                if (temporal.dato == dato)
                {
                    return temporal;
                }
                temporal = temporal.sig;
            }
            return null;
        }
        public void Dijkstra(string origen, string destino)
        {
            // Encontrar los vértices correspondientes al origen y destino
            Vertice vOrigen = Buscar(origen); // Busca y asigna el vértice de origen
            Vertice vDestino = Buscar(destino); // Busca y asigna el vértice de destino
            // Verifica si el vértice de origen o destino no existen y muestra un mensaje de error
            if (vOrigen == null || vDestino == null)
            {
                Console.WriteLine("El vértice origen o destino no existe.");
                return; // Termina la ejecución del método si no se encuentran los vértices
            }
            // Inicializar y almacenar las distancias y vértices previos visitados en una estructura de lista simple
            ListaSimpleDistancias listaDistancias = new ListaSimpleDistancias(); // Lista para almacenar distancias desde el origen
            ListaSimple visitados = new ListaSimple(); // Lista para registrar vértices ya visitados
            // Inicializa las distancias de todos los vértices
            Vertice actual = lista_primero; // Apunta al primer vértice de la lista de vértices
            while (actual != null)
            {
                // Establece la distancia del origen como 0 y las demás como infinito (int.MaxValue)
                int distanciaInicial;
                if (actual.dato == vOrigen.dato) { distanciaInicial = 0; }
                else { distanciaInicial = int.MaxValue; }
                listaDistancias.AgregarDistancias(actual, distanciaInicial, null); // Agrega el vértice y su distancia a la lista de distancias
                actual = actual.sig; // Avanza al siguiente vértice in la lista
            }
            // Aplica el algoritmo de Dijkstra hasta que todos los vértices hayan sido visitados
            while (visitados.cantidadVisitados < cantidadVertices)
            {
                // Obtiene el siguiente vértice no visitado con la menor distancia acumulada
                ListaSimpleDistancias.NodoDistancia verticeActual = ObtenerVNoVisitadoConMenorDistancia(listaDistancias, visitados);
                // Si no hay un vértice alcanzable, se muestra un mensaje y se detiene la ejecución
                if (verticeActual == null)
                {
                    break; // no usar return aqui! para permitir mostrar el resultado final, ya que  se debe
                           // permitir que el algoritmo continúe con la verificación final en lugar de terminar abruptamente cuando no hay más vértices alcanzables.
                }
                // Agrega el vértice actual a la lista de visitados
                visitados.AgregarVisitado(verticeActual.vertice);

                // Solo actualizar distancias si el vértice actual es alcanzable (distancia no infinita)
                if (verticeActual.costo != int.MaxValue)
                {
                    // Actualiza las distancias de los vértices adyacentes
                    Arista arista = verticeActual.vertice.lista_aristas; // Obtiene la lista de aristas del vértice actual
                    while (arista != null)
                    {
                        // Obtiene el nodo de distancia del vértice destino de la arista actual
                        ListaSimpleDistancias.NodoDistancia nodoDestino = listaDistancias.obtenerNodo(arista.destino);
                        int nuevadistancia = verticeActual.costo + arista.costo; // Calcula la nueva distancia acumulada
                        // Si la nueva distancia es menor que la distancia previamente conocida, la actualiza
                        if (nuevadistancia < nodoDestino.costo)
                        {
                            nodoDestino.costo = nuevadistancia; // Actualiza la distancia
                            nodoDestino.Previo = verticeActual.vertice; // Actualiza el vértice previo para rastrear el camino
                        }
                        arista = arista.sig; // Avanza a la siguiente arista
                    }
                }
            }
            // Mostrar el resultado final
            if (listaDistancias.obtenerNodo(vDestino).costo == int.MaxValue)
            {
                // Si la distancia al destino es infinita, significa que no hay camino
                Console.WriteLine("No se puede encontrar un camino hacia el vértice destino.");
            }
            else
            {
                // Si se encontró un camino, muestra el camino y el costo total
                Console.WriteLine("El camino más corto desde " + origen + " hasta " + destino + " es:");
                Vertice actual2 = vDestino;
                string camino = actual2.dato.ToString(); // Inicia la cadena con el destino                    
                while (actual2.dato != vOrigen.dato)
                {
                    //validación dentro del bucle while para verificar si nodoActual o nodoActual.previo son null, por que nunca fueron procesados(maxvalue)
                    //antes de intentar acceder a ellos.
                    ListaSimpleDistancias.NodoDistancia nodoActual = listaDistancias.obtenerNodo(actual2);
                    if (nodoActual == null || nodoActual.Previo == null)
                    {
                        Console.WriteLine("No se puede encontrar un camino hacia el vértice destino.");
                        return;
                    }
                    // Retrocede a través de los vértices previos para formar el camino
                    actual2 = nodoActual.Previo;
                    camino = actual2.dato.ToString() + " -> " + camino; // Añade el vértice al camino
                }
                Console.WriteLine(camino); // Muestra el camino encontrado
                Console.WriteLine("Costo total: " + listaDistancias.obtenerNodo(vDestino).costo); // Muestra el costo total del camino
            }
        }

        private ListaSimpleDistancias.NodoDistancia ObtenerVNoVisitadoConMenorDistancia(ListaSimpleDistancias listaDistancias, ListaSimple visitados)
        {
            ListaSimpleDistancias.NodoDistancia temp = listaDistancias.PrimerNodo; // Apunta al primer nodo de la lista de distancias
            ListaSimpleDistancias.NodoDistancia menorNodo = null; // Inicializa el nodo con menor distancia como null         
            while (temp != null)
            {
                // Verifica si el vértice no está en la lista de visitados y si es el nodo con menor costo encontrado
                if (!visitados.buscarVisitados(temp.vertice) && (menorNodo == null || temp.costo < menorNodo.costo))
                {
                    menorNodo = temp; // Actualiza el nodo con la menor distancia
                }
                temp = temp.siguiente; // Avanza al siguiente nodo de la lista
            }
            return menorNodo; // Retorna el nodo con la menor distancia no visitado
        }
    }
}
