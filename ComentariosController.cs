using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TrabalhoPim4API.Data;
using TrabalhoPim4API.DTOs;
using TrabalhoPim4API.Models;

namespace TrabalhoPim4API.Controllers
{
    [Route("api/chamados/{idChamado}/comentarios")]
    [ApiController]
    [Authorize]
    public class ComentariosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ComentariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ComentarioDTO>>> GetComentarios(int idChamado)
        {
            var chamadoExists = await _context.Chamados.AnyAsync(c => c.Id == idChamado);
            if (!chamadoExists)
            {
                return NotFound(new { message = "Chamado não encontrado" });
            }

            var comentarios = await _context.Comentarios
                .Include(c => c.Usuario)
                .Where(c => c.IdChamado == idChamado)
                .OrderBy(c => c.DataHora)
                .Select(c => new ComentarioDTO
                {
                    Id = c.Id,
                    IdChamado = c.IdChamado,
                    IdUsuario = c.IdUsuario,
                    Texto = c.Texto,
                    DataHora = c.DataHora,
                    NomeUsuario = c.Usuario != null ? c.Usuario.Nome : null
                })
                .ToListAsync();

            return Ok(comentarios);
        }

        [HttpPost]
        public async Task<ActionResult<ComentarioDTO>> CreateComentario(
            int idChamado,
            [FromBody] CreateComentarioDTO request)
        {
            var chamadoExists = await _context.Chamados.AnyAsync(c => c.Id == idChamado);
            if (!chamadoExists)
            {
                return NotFound(new { message = "Chamado não encontrado" });
            }

            var userId = GetCurrentUserId();

            var comentario = new Comentario
            {
                IdChamado = idChamado,
                IdUsuario = userId,
                Texto = request.Texto,
                DataHora = DateTime.UtcNow
            };

            _context.Comentarios.Add(comentario);
            await _context.SaveChangesAsync();

            var comentarioDTO = new ComentarioDTO
            {
                Id = comentario.Id,
                IdChamado = comentario.IdChamado,
                IdUsuario = comentario.IdUsuario,
                Texto = comentario.Texto,
                DataHora = comentario.DataHora
            };

            return CreatedAtAction(nameof(GetComentarios), new { idChamado = idChamado }, comentarioDTO);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComentario(int idChamado, int id)
        {
            var comentario = await _context.Comentarios
                .FirstOrDefaultAsync(c => c.Id == id && c.IdChamado == idChamado);

            if (comentario == null)
            {
                return NotFound(new { message = "Comentário não encontrado" });
            }

            var userId = GetCurrentUserId();
            if (comentario.IdUsuario != userId)
            {
                return Forbid();
            }

            _context.Comentarios.Remove(comentario);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
