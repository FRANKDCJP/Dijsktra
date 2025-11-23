using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Grafo gf = new Grafo(5);

            gf.MostrarVertices();
            gf.LlenarMatriz();
            gf.MostrarMatriz();
            gf.CrearGrafo();
            gf.Recorrer(gf.lista_primero);
            string origen, destino;
            do
            {
                Console.WriteLine("\nCalculando distancias mínimas");
                Console.Write("Ingrese el vértice de origen (0 para salir): ");
                origen = Console.ReadLine().ToUpper();
                if (origen == "0") break;

                Console.Write("Ingrese el vértice de destino (0 para salir): ");
                destino = Console.ReadLine().ToUpper();
                if (destino == "0") break;

                gf.Dijkstra(origen, destino);
            } while (true);

            Console.ReadKey();
        }
    }
}
