using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace caso01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] depoaguilar = { 3700, 3200, 2300, 2200, 3500, 2100, 3900, 8000, 2500, 3100 };
                        //POSICION: 0    1     2      3     4     5     6     7     8     9
            int longaguilar, obdepo;
            double promedio;
            //llamamos a las funciones
            longaguilar = tamanio(depoaguilar);
            obdepo = obtenerDeposito(depoaguilar, 2);
            promedio = promedioDepositos(depoaguilar);
            Console.WriteLine("Longitud: " + longaguilar);
            Console.WriteLine("Depósito: " + obdepo);
            Console.WriteLine("Promedio: " + promedio);
        }
        //Función tamanio que retorne la cantidad de elementos del arreglo
        static int tamanio( int[] depoaguilar)
        {
            return depoaguilar.Length;
        }
        // Función obtenerDeposito que reciba una posición y retorne el depósito almacenado en dicha posición
        static int obtenerDeposito( int[] depoaguilar, int pos)
        {
            return depoaguilar[pos];
        }
        // Funcion promedioDepositos que retorne el promedio de todos los depósitos
        static double promedioDepositos(int[] depoaguilar)
        {
            int suma = 0;
            for (int i = 0; i < depoaguilar.Length; i++)
            {
                suma += depoaguilar[i];
                
            }
            return 1.0 * suma/depoaguilar.Length;
        }

    }
}
