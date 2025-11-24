using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgendaContactos
{
    // Nodo de la lista simplemente enlazada que almacena un contacto y referencia al siguiente nodo
    public class Nodo
    {
        public Contacto Dato { get; set; }
        public Nodo Siguiente { get; set; }

        public Nodo(Contacto contacto)
        {
            Dato = contacto;
            Siguiente = null;
        }
    }
}
