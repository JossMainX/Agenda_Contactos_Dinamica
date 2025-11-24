using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgendaContactos
{
    // Clase que representa un contacto de la agenda
    public class Contacto
    {
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }

        public Contacto(string nombre, string telefono, string correo)
        {
            Nombre = nombre ?? throw new ArgumentNullException(nameof(nombre));
            Telefono = telefono ?? string.Empty;
            Correo = correo ?? string.Empty;
        }

        public override string ToString()
        {
            return $"Nombre: {Nombre}, Teléfono: {Telefono}, Correo: {Correo}";
        }
    }
}
