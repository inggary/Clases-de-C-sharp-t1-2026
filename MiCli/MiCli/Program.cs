//using Tarea2;
//using Tarea3;
using System.Text.RegularExpressions;

namespace MiPrimeraApp // 2. Espacio de nombres (para organizar código)
{
    class Program // 3. Clase (contenedor de tu lógica)
    {

        static void Main(string[] args) // 4. Método Main (El punto de entrada)
        {

            string captura;
            int num1;

            Console.WriteLine("Digite el numero 1:");
            captura = Console.ReadLine()!;
            
            try
            {
                num1 = int.Parse(captura);
            }
            catch (Exception e)
            {
                captura = Regex.Replace(captura, @"\D","");
                Console.WriteLine($"Seguro quisiste decir: {captura}.");
                num1 = int.Parse(captura);
                //throw;
            }
            

            Console.WriteLine("\nDigite el numero 2:");
            int num2 = int.Parse(Console.ReadLine()!);

            int res = num1 + num2;

            Console.WriteLine($"\n\nEl resultado es: {res}");
            

        }
    }
}