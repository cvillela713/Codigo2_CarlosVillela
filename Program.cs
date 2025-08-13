class Program
{
    static void Main(string[] args)
    {
        Proveedor proveedor = new Proveedor("LENOVO", "5505-1234");

        Producto producto = new Producto("Laptop", 1500, proveedor);

        producto.MostrarInfo();
    }
}