using System;

namespace AgendaContactos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ListaEnlazadaAgenda agenda = new ListaEnlazadaAgenda();
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine();
                Console.WriteLine("=== Agenda de Contactos (Lista Enlazada) ===");
                Console.WriteLine("1. Agregar contacto");
                Console.WriteLine("2. Eliminar contacto por nombre");
                Console.WriteLine("3. Mostrar contactos");
                Console.WriteLine("4. Poblar demo (3 contactos)");
                Console.WriteLine("5. Salir");
                Console.Write("Selecciona una opción: ");
                string opcion = Console.ReadLine();

                Console.WriteLine();

                switch (opcion)
                {
                    case "1":
                        Agregar(agenda);
                        break;
                    case "2":
                        Eliminar(agenda);
                        break;
                    case "3":
                        agenda.MostrarContactos();
                        break;
                    case "4":
                        PoblarDemo(agenda);
                        break;
                    case "5":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intenta de nuevo.");
                        break;
                }
            }

            Console.WriteLine("Saliendo... Presiona Enter para cerrar.");
            Console.ReadLine();
        }

        // Método para agregar contactos desde la consola
        private static void Agregar(ListaEnlazadaAgenda agenda)
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? string.Empty;

            Console.Write("Teléfono: ");
            string telefono = Console.ReadLine() ?? string.Empty;

            Console.Write("Correo: ");
            string correo = Console.ReadLine() ?? string.Empty;

            Contacto nuevo = ContactoFactory.Crear(nombre, telefono, correo);
            agenda.AgregarContacto(nuevo);

            Console.WriteLine("Contacto agregado correctamente.");
        }

        // Método para eliminar contactos desde la consola
        private static void Eliminar(ListaEnlazadaAgenda agenda)
        {
            Console.Write("Nombre del contacto a eliminar: ");
            string nombre = Console.ReadLine() ?? string.Empty;

            bool eliminado = agenda.EliminarPorNombre(nombre);

            if (eliminado)
                Console.WriteLine($"Contacto '{nombre}' eliminado.");
            else
                Console.WriteLine($"No se encontró un contacto con el nombre '{nombre}'.");
        }

        // Carga 3 contactos de prueba
        private static void PoblarDemo(ListaEnlazadaAgenda agenda)
        {
            agenda.AgregarContacto(ContactoFactory.Crear("María Pérez", "809-555-0101", "maria.perez@example.com"));
            agenda.AgregarContacto(ContactoFactory.Crear("Juan Rodríguez", "809-555-0202", "juan.rodriguez@example.com"));
            agenda.AgregarContacto(ContactoFactory.Crear("Ana Gómez", "809-555-0303", "ana.gomez@example.com"));

            Console.WriteLine("Agenda poblada con 3 contactos de demo.");
        }
    }
}
