namespace Tarea3
{
    public class Ejercicio3
    {
        public static void separar_correo()
        {
            string correo = "gpimentel@itla.edu.do";

            string[] separar_texto = correo.Split('@');

            Console.WriteLine(separar_texto[1]);
        }
    }
}