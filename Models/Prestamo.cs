namespace BibliotecaAPI.Models
{
    public class Prestamo
    {
        public int Id { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public DateTime? FechaDevolucion { get; set; } // Null si no se ha devuelto
        public decimal MultaAcumulada { get; set; }
        
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;

        public int LibroId { get; set; }
        public Libro Libro { get; set; } = null!;
    }
}