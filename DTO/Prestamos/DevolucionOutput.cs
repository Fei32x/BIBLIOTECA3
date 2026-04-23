namespace BibliotecaAPI.DTOs.Prestamos
{
    public class DevolucionOutput
    {
        public int PrestamoId { get; set; }
        public int DiasRetraso { get; set; }
        public decimal TotalMulta { get; set; }
        public string Mensaje { get; set; } = string.Empty;
    }
}