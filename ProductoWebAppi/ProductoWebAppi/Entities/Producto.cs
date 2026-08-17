namespace ProductoWebAppi.Entities
{
    public class Producto
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public Estado Estado { get; set; }

        public bool Activo { get; set; }
    }
}
