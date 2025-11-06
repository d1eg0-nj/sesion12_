using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace caso01_global
{
    internal class Program
    {
        //deposito es una variable global
        static int[] depoaguilar = { 3700, 3200, 2300, 2200, 3500, 2100, 3900, 8000, 2500, 3100 };
                        //POSICION: 0    1     2      3     4     5     6     7     8     9
        static int longaguilar, obdepo, mayor, menor, cant1, cant2, pridepo, ultdepo, segudepo, penuldepo;
        static double promedio;
        static void Main(string[] args)
        {
            //llamamos a las funciones
            longaguilar = tamanio();
            obdepo = obtenerDeposito(2);
            promedio = promedioDepositos();
            mayor = depositoMayor();
            menor = depositoMenor();
            cant1 = cantidadMayores3000();
            cant2 = cantidadMenores2500();
            pridepo = posPrimerDeposito();
            ultdepo =posUltimoDeposito();
            segudepo = posSegundoDeposito();
            penuldepo = posPenultimoDeposito();
            generarDeposito();
            imprimeResultados();
        }
        static void imprimeResultados()
        {
            Console.WriteLine("Longitud: " + longaguilar);
            Console.WriteLine("Depósito: " + obdepo);
            Console.WriteLine("Promedio: " + promedio);
            Console.WriteLine("Depósito mayor: " + mayor);
            Console.WriteLine("Depósito menor: " + menor);
            Console.WriteLine("Cantidad mayor: " + cant1);
            Console.WriteLine("Cantidad menor: " + cant2);
            Console.WriteLine("Primer depósito: " + pridepo);
            Console.WriteLine("Ultimo depósito: " + ultdepo);
            Console.WriteLine("Segundo deposito: " + segudepo);
            Console.WriteLine("Penultimo depósito: " + penuldepo);
        }
        //Función tamanio que retorne la cantidad de elementos del arreglo
        static int tamanio()
        {
            return depoaguilar.Length;
        }
        // Función obtenerDeposito que reciba una posición y retorne el depósito almacenado en dicha posición
        static int obtenerDeposito(int pos)
        {
            return depoaguilar[pos];
        }
        // Funcion promedioDepositos que retorne el promedio de todos los depósitos
        static double promedioDepositos()
        {
            int suma = 0;
            for (int i = 0; i < depoaguilar.Length; i++)
            {
                suma += depoaguilar[i];

            }
            return 1.0 * suma / depoaguilar.Length;
        }
        //Función depositoMayor que retorne el mayor de los depósitos almacenados
        static int depositoMayor()
        {
            int mayor = depoaguilar[0];
            for (int i = 0; i < depoaguilar.Length; i++)
            {
                if (depoaguilar[i] > mayor)
                    mayor = depoaguilar[i];
            }
            return mayor;
        }
        //Función depositoMenor que retorne el menor de los depósitos almacenados
        static int depositoMenor()
        {
            int menor = depoaguilar[0];
            for (int i = 0; i < depoaguilar.Length; i++)
            {
                if (depoaguilar[i] < menor)
                    menor = depoaguilar[i];
            }
            return menor;
        }
        //Función cantidadMayores3000 que retorne la cantidad de depósitos mayores a 3000.
        static int cantidadMayores3000()
        {
            int can1 = 0;

            for (int i = 0; i < depoaguilar.Length; i++)
            {
                if (depoaguilar[i] > 3000)
                    can1++;
            }
            return can1;
        }
        //Función cantidadMenores2500 que retorne la cantidad de depósitos menores a 2500
        static int cantidadMenores2500()
        {
            int can2 = 0;
            for (int i = 0; i < depoaguilar.Length; i++)
            {
                if (depoaguilar[i] < 2500)
                    can2++;
            }
            return can2;
        }
        //Función posPrimerDeposito que retorne la posición del primer depósito encontrado en el rango de 2000 a 2500. En caso no exista, deberá retornar -1
        static int posPrimerDeposito()
        {
            for (int i = 0; i < depoaguilar.Length; i++)
            {
                if (depoaguilar[i] >= 2000 && depoaguilar[i] <= 2500)
                    return i;
            }
            return -1;
        }
        //Función posUltimoDeposito que retorne la posición del último depósito encontrado en el rango de 3500 a 4000. En caso no exista, deberá retornar -1
        static int posUltimoDeposito()
        {
            for(int i = depoaguilar.Length-1; i>=0 ; i--)
            {
                if (depoaguilar[i] >= 3500 && depoaguilar[i] <= 4000)
                    return i;
            }
            return -1;
        }
        //Un método posPrimerDeposito que retorne la posición del primer depósito encontrado en el rango de 2000 a 2500. En caso no exista, deberá retornar -1
        static int posSegundoDeposito()
        {
            int can = 0;
            for (int i = 0; i < depoaguilar.Length; i++)
            {
                if (depoaguilar[i] >= 2000 && depoaguilar[i] <= 2500)
                {
                    can++;
                    if (can == 2)
                    return i;
                }
            }
            return -1;
        }
        //Función posPenultimoDeposito que retorne la posición del último depósito encontrado en el rango de 3500 a 4000. En caso no exista, deberá retornar -1
        static int posPenultimoDeposito()
        {
            int can = 0;
            for (int i = depoaguilar.Length - 1; i >= 0; i--)
            {
                if (depoaguilar[i] >= 3500 && depoaguilar[i] <= 4000)
                {
                    can++;
                    if (can == 2)
                    return i;
                }   
            }
            return -1;
        }
        //Función posPenultimoDeposito que retorne la posición del penultimo  impar depósito encontrado en el rango de 3500 a 4000. En caso no exista, deberá retornar -1
        static int posPenultimoDepositoimpar()
        {
            int can = 0;
            for (int i = depoaguilar.Length - 1; i >= 0; i--)
            {
                if (depoaguilar[i]%2 == 1 && depoaguilar[i] >= 3500 && depoaguilar[i] <= 4000)
                {
                    can++;
                    if (can == 2)
                        return i;
                }
            }
            return -1;
        }
        static void generarDeposito()
        {
            Random rand = new Random();
            for (int i = 0; i < depoaguilar.Length; i++)
            {
                depoaguilar[i] = rand.Next(2000, 10001);
            }
            for (int i = 0; i < depoaguilar.Length; i++)
            {
                Console.WriteLine(depoaguilar[i]);
            }
        }
        //Un método reemplazarDepósito que reciba como parámetros la posición y el nuevo depósito y ejecute el reemplazo en el arreglo.
        static void intercambiarDepósito(int pos1, int pos2)
        {
            int aux = depoaguilar[pos1];
            depoaguilar[pos1] = depoaguilar[pos2];
            depoaguilar[pos2] = depoaguilar[pos1];

        }
    }
}
