
namespace Manejador_menu
{
    public class Funct_Manejador_menu
    {
        
        public static string Imprimir_Listas(List<string> opciones)
        {
            for (int id = 0; id<opciones.Count; id++)
            {
                Console.WriteLine($"{id+1}. {opciones[id]}");
            }
            Console.WriteLine("Elegir: ");
            string eleccion = opciones[int.Parse(Console.ReadLine()!) - 1];
            return eleccion;
        }

    }
}






