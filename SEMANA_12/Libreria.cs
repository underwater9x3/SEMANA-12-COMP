using System;

namespace SEMANA_12
{
    internal class Libreria
    {
        string[] nombres = new string[0];
        decimal[] precios = new decimal[0];

        public void Registrar()
        {
            Console.Write("\nNombre del libro: ");
            string nom = Console.ReadLine();
            if (nom == "") return;

            for (int i = 0; i < nombres.Length; i++)
                if (nombres[i].ToLower() == nom.ToLower()) return;

            Console.Write("Precio del libro: ");
            string p = Console.ReadLine();
            decimal precio;
            if (!decimal.TryParse(p, out precio)) return;
            if (precio < 0 || precio > 1000) return;

            Array.Resize(ref nombres, nombres.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);

            nombres[nombres.Length - 1] = nom;
            precios[precios.Length - 1] = precio;
        }

        public void Mostrar()
        {
            if (nombres.Length == 0) return;

            Console.WriteLine("\n--- LISTA DE LIBROS ---");
            for (int i = 0; i < nombres.Length; i++)
                Console.WriteLine(nombres[i] + " - S/ " + precios[i]);
        }

        public void Modificar()
        {
            Console.Write("\nNombre del libro a modificar: ");
            string buscado = Console.ReadLine();
            if (buscado == "") return;

            int pos = -1;
            for (int i = 0; i < nombres.Length; i++)
                if (nombres[i].ToLower() == buscado.ToLower())
                    pos = i;

            if (pos == -1)
            {
                Console.WriteLine("El libro no existe.");
                return;
            }

            Console.Write("Nuevo nombre: ");
            string nuevo = Console.ReadLine();
            if (nuevo == "") return;

            for (int i = 0; i < nombres.Length; i++)
                if (i != pos && nombres[i].ToLower() == nuevo.ToLower())
                    return;

            Console.Write("Nuevo precio: ");
            string px = Console.ReadLine();
            decimal precio;
            if (!decimal.TryParse(px, out precio)) return;
            if (precio < 0 || precio > 1000) return;

            nombres[pos] = nuevo;
            precios[pos] = precio;
        }

        public void Eliminar()
        {
            Console.Write("\nNombre del libro a eliminar: ");
            string buscado = Console.ReadLine();
            if (buscado == "") return;

            int pos = -1;
            for (int i = 0; i < nombres.Length; i++)
                if (nombres[i].ToLower() == buscado.ToLower())
                    pos = i;

            if (pos == -1)
            {
                Console.WriteLine("El libro no existe.");
                return;
            }

            for (int i = pos; i < nombres.Length - 1; i++)
            {
                nombres[i] = nombres[i + 1];
                precios[i] = precios[i + 1];
            }

            Array.Resize(ref nombres, nombres.Length - 1);
            Array.Resize(ref precios, precios.Length - 1);
        }
    }
}
