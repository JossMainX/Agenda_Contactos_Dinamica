using System;
using System.Collections.Generic;
using System.Text;

namespace AgendaContactos
{
    // Clase que implementa la lista simplemente enlazada para gestionar contactos
    public class ListaEnlazadaAgenda
    {
        private Nodo cabeza;
        private int tamaño;

        public ListaEnlazadaAgenda()
        {
            cabeza = null;
            tamaño = 0;
        }

        // Agrega un contacto al final de la lista
        public void AgregarContacto(Contacto contacto)
        {
            if (contacto == null) throw new ArgumentNullException(nameof(contacto));

            Nodo nuevo = new Nodo(contacto);

            // Si la lista está vacía, el nuevo nodo es la cabeza
            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                // Recorre hasta el último nodo
                Nodo actual = cabeza;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = nuevo;
            }

            tamaño++;
        }

        // Elimina un contacto por nombre (primera coincidencia)
        public bool EliminarPorNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return false;

            string buscado = nombre.Trim().ToLowerInvariant();
            Nodo actual = cabeza;
            Nodo anterior = null;

            while (actual != null)
            {
                // Comparación case-insensitive
                if (actual.Dato.Nombre?.Trim().ToLowerInvariant() == buscado)
                {
                    // Si es la cabeza
                    if (anterior == null)
                    {
                        cabeza = actual.Siguiente;
                    }
                    else
                    {
                        anterior.Siguiente = actual.Siguiente;
                    }

                    tamaño--;
                    return true;
                }

                anterior = actual;
                actual = actual.Siguiente;
            }

            return false; // no encontrado
        }

        // Devuelve todos los contactos como lista
        public List<Contacto> ObtenerTodos()
        {
            List<Contacto> lista = new List<Contacto>();
            Nodo actual = cabeza;

            while (actual != null)
            {
                lista.Add(actual.Dato);
                actual = actual.Siguiente;
            }

            return lista;
        }

        // Muestra los contactos en consola
        public string MostrarContactos()
        {
            StringBuilder sb = new StringBuilder();
            Nodo actual = cabeza;
            int index = 1;

            if (actual == null)
            {
                sb.AppendLine("La agenda está vacía.");
                Console.WriteLine("La agenda está vacía.");
                return sb.ToString();
            }

            while (actual != null)
            {
                sb.AppendLine($"{index}. {actual.Dato}");
                Console.WriteLine($"{index}. {actual.Dato}");
                index++;
                actual = actual.Siguiente;
            }

            return sb.ToString();
        }

        public int Tamaño()
        {
            return tamaño;
        }
    }
}
