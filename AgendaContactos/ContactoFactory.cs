namespace AgendaContactos
{
    // Factory simple para crear contactos
    public static class ContactoFactory
    {
        public static Contacto Crear(string nombre, string telefono, string correo)
        {
            return new Contacto(nombre.Trim(), telefono.Trim(), correo.Trim());
        }
    }
}
