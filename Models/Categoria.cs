namespace BibliotecaAPI.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;

        public List<Libro> Libros { get; set; } = new List<Libro>();
    }
}