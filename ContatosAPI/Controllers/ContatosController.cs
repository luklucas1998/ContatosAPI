using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContatosAPI.Data;
using ContatosAPI.Models;

namespace ContatosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContatosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContatosController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/contatos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Contato>>> Get()
        {
            return await _context.Contatos.ToListAsync();
        }

        // GET /api/contatos/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Contato>> Get(int id)
        {
            var contato = await _context.Contatos.FindAsync(id);
            if (contato == null) return NotFound();
            return contato;
        }

        // POST /api/contatos
        [HttpPost]
        public async Task<ActionResult<Contato>> Post(Contato contato)
        {
            _context.Contatos.Add(contato);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = contato.Id }, contato);
        }

        // PUT /api/contatos/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Contato contato)
        {
            if (id != contato.Id) return BadRequest();
            _context.Entry(contato).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/contatos/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var contato = await _context.Contatos.FindAsync(id);
            if (contato == null) return NotFound();
            _context.Contatos.Remove(contato);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
