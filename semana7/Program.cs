using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
              *Usando la ER FOR
            //DECLARAMOS VARIABLES
            int numero;

            //Pedimos el ingreso del numero
            Console.Write("Ingrese un número entero: ");
            numero=Convert.ToInt32(Console.ReadLine());

            //Configurar la ER for
            for (int contador = 1; contador <= 12; contador++)
            {
                Console.WriteLine(numero + "*" + contador + "=" + (numero * contador));
            }*/



            //USANDO WHILE
            int numero, contador = 1;

            Console.Write("Ingrese un número entero: ");
            numero=Convert.ToInt32(Console.ReadLine());

            //Estructura Repetitiva WHILE
            while (contador <= 12)
            {
                Console.WriteLine(numero + "*" + contador + "=" + (contador * numero));
            }
        }
    }
}
