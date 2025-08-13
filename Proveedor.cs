using System;
class Proveedor
{
    public string Nombre { get; set; }
    public string Telefono { get; set; }

    public Proveedor(string nombre, string telefono)
    {
        Nombre = nombre;
        Telefono = telefono;
    }
}
