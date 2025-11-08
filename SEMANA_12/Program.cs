using System;

namespace SEMANA_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conti = "s";
            Libreria lib = new Libreria();

            while (conti == "s")
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE LIBROS ===\n");
                Console.WriteLine("1. Registrar");
                Console.WriteLine("2. Mostrar");
                Console.WriteLine("3. Modificar");
                Console.WriteLine("4. Eliminar");
                Console.WriteLine("0. Salir\n");

                int opc;
                while (!int.TryParse(Console.ReadLine(), out opc) || opc < 0 || opc > 4) { }

                if (opc == 0) return;
                if (opc == 1) lib.Registrar();
                if (opc == 2) lib.Mostrar();
                if (opc == 3) lib.Modificar();
                if (opc == 4) lib.Eliminar();

                Console.Write("\n¿Desea continuar? (s/n): ");
                conti = Console.ReadLine().ToLower();
            }
        }
    }
}
