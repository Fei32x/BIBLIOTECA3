using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaAPI.Data;
using BibliotecaAPI.Models;
using BibliotecaAPI.DTOs.Prestamos;

namespace BibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrestamosController : ControllerBase
    {
        private readonly BibliotecaContext _context;

        public PrestamosController(BibliotecaContext context)
        {
            _context = context;
        }

        [HttpPost("prestar")]
        public async Task<ActionResult> PrestarLibro(RegistrarPrestamoInput entrada)
        {
            var libro = await _context.Libros.FindAsync(entrada.LibroId);
            if (libro == null) return NotFound("Libro no encontrado");
            if (libro.Stock <= 0) return BadRequest("Libro no disponible (sin stock)");

            // Descontar stock
            libro.Stock -= 1;

            var prestamo = new Prestamo
            {
                UsuarioId = entrada.UsuarioId,
                LibroId = entrada.LibroId,
                FechaPrestamo = DateTime.Now,
                FechaVencimiento = DateTime.Now.AddDays(21), // 3 semanas
                MultaAcumulada = 0
            };

            _context.Prestamos.Add(prestamo);
            await _context.SaveChangesAsync();

            return Ok(new { 
                Mensaje = "Préstamo registrado", 
                Vence = prestamo.FechaVencimiento,
                StockRestante = libro.Stock 
            });
        }

        [HttpPost("devolver/{id}")]
        public async Task<ActionResult<DevolucionOutput>> DevolverLibro(int id)
        {
            var prestamo = await _context.Prestamos.Include(p => p.Libro).FirstOrDefaultAsync(p => p.Id == id);
            
            if (prestamo == null) return NotFound("Préstamo no registrado");
            if (prestamo.FechaDevolucion != null) return BadRequest("Este libro ya fue devuelto");

            DateTime hoy = DateTime.Now;
            prestamo.FechaDevolucion = hoy;
            
            // Incrementar stock
            prestamo.Libro.Stock += 1;

            // Lógica de Multas
            int diasRetraso = (hoy - prestamo.FechaVencimiento).Days;
            decimal multa = 0;

            if (diasRetraso > 0)
            {
                if (diasRetraso <= 7)
                {
                    multa = diasRetraso * 2; // 2bs diarios los primeros 7 días
                }
                else
                {
                    // Primeros 7 días a 2bs = 14bs
                    // Resto de días a 5bs
                    int diasExtra = diasRetraso - 7;
                    multa = 14 + (diasExtra * 5);
                }
            }

            prestamo.MultaAcumulada = multa;
            await _context.SaveChangesAsync();

            return Ok(new DevolucionOutput
            {
                PrestamoId = prestamo.Id,
                DiasRetraso = diasRetraso > 0 ? diasRetraso : 0,
                TotalMulta = multa,
                Mensaje = multa > 0 ? "Devolución con retraso" : "Devolución a tiempo"
            });
        }
    }
}