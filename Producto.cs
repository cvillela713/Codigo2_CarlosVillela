using System;
class Producto
{
    public string Nombre { get; set; }
    public double Precio { get; set; }
    public Proveedor Proveedor { get; set; }

    public Producto(string nombre, double precio, Proveedor proveedor)
    {
        Nombre = nombre;
        Precio = precio;
        Proveedor = proveedor;
    }

    public void MostrarInfo()
    {
        Console.WriteLine("Producto: " + Nombre);
        Console.WriteLine("Precio: Q." + Precio);
        Console.WriteLine("Proveedor: " + Proveedor.Nombre);
        Console.WriteLine("Teléfono Proveedor: " + Proveedor.Telefono);
    }
}
