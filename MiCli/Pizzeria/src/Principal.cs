
using Database;
using Manejador_menu;

namespace Principal
{
    public class ProyectoPrincipal
    {
        public static void Pizzeria_program()
        {

            Dictionary<string, List<string>> menu = Datos.menu;


            Console.WriteLine("Bienvenida a Bella Napoli");
            
            Console.WriteLine("Favor seleccionar el numero correspondiente de la pizza a elegir: ");
            
            string eleccion_tipo_pizza = Funct_Manejador_menu.Imprimir_Listas(menu.Keys.ToList());
            Console.WriteLine($"\nMuy bien acabaste de seleccionar {eleccion_tipo_pizza}\n\n\n\n\n\n");

            Console.WriteLine("Favor seleccionar el numero correspondiente del ingrediente a elegir: ");
            string eleccion_ingrediente = Funct_Manejador_menu.Imprimir_Listas(menu[eleccion_tipo_pizza]);
            Console.WriteLine(eleccion_ingrediente);

            Console.WriteLine($"\n\n\n\nFACTURA\n{new string('-',50)}\nLa pizza que selecciono es tipo {eleccion_tipo_pizza}, y los sabores son Queso, Tomate y {eleccion_ingrediente}");
        }
    }
}






