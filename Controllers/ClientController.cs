using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veebipood.Data;
using Veebipood.Models;

namespace Veebipood.Controllers
{
    [ApiController]
    [Route("api/clients")] // маленькими буквами, совпадает с api.ts
    public class ClientController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ClientController(AppDbContext context)
        {
            _context = context;
        }

        // Все клиенты
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clients = await _context.Clients
                .Include(c => c.ContactInfo)
                .Include(c => c.Address)
                .ToListAsync();
            return Ok(clients);
        }

        // Клиент по ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var client = await _context.Clients
                .Include(c => c.ContactInfo)
                .Include(c => c.Address)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (client == null)
                return NotFound();

            return Ok(client);
        }
    }
}
