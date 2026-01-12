using Microsoft.AspNetCore.Mvc;
using SumaApi3.Data;
using SumaApi3.Models;
using Microsoft.EntityFrameworkCore;

namespace SumaApi3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SumaController : ControllerBase
    {
        private readonly SumaDbContext _context;

        public SumaController(SumaDbContext context)
        {
            _context = context;
        }

        // Endpoint POST: api/suma
        [HttpPost]
        public async Task<ActionResult<Suma>> Sumar([FromBody] Suma datos)
        {
            datos.Resultado = datos.Numero1 + datos.Numero2;

            _context.Sumas.Add(datos);
            await _context.SaveChangesAsync();

            return Ok(datos);
        }

        // Endpoint GET: api/suma
        [HttpGet]
        public async Task<ActionResult<List<Suma>>> GetSumas()
        {
            return await _context.Sumas.ToListAsync();
        }
    }
}
