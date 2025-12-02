using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TrabalhoPim4API.Data;
using TrabalhoPim4API.DTOs;
using TrabalhoPim4API.Models;

namespace TrabalhoPim4API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ChamadosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ChamadosController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ChamadoDTO>>> GetChamados(
            [FromQuery] string? status = null,
            [FromQuery] string? categoria = null,
            [FromQuery] string? busca = null)
        {
            var query = _context.Chamados
                .Include(c => c.Usuario)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(c => c.Status == status);
            }

            if (!string.IsNullOrEmpty(categoria))
            {
                query = query.Where(c => c.Categoria == categoria);
            }

            if (!string.IsNullOrEmpty(busca))
            {
                query = query.Where(c => c.Titulo.Contains(busca) || c.Descricao.Contains(busca));
            }

            var chamados = await query
                .OrderByDescending(c => c.DataAbertura)
                .Select(c => new ChamadoDTO
                {
                    Id = c.Id,
                    IdUsuario = c.IdUsuario,
                    Titulo = c.Titulo,
                    Descricao = c.Descricao,
                    Categoria = c.Categoria,
                    Status = c.Status,
                    DataAbertura = c.DataAbertura,
                    DataAtualizacao = c.DataAtualizacao,
                    NomeUsuario = c.Usuario != null ? c.Usuario.Nome : null
                })
                .ToListAsync();

            return Ok(chamados);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ChamadoDTO>> GetChamado(int id)
        {
            var chamado = await _context.Chamados
                .Include(c => c.Usuario)
                .Where(c => c.Id == id)
                .Select(c => new ChamadoDTO
                {
                    Id = c.Id,
                    IdUsuario = c.IdUsuario,
                    Titulo = c.Titulo,
                    Descricao = c.Descricao,
                    Categoria = c.Categoria,
                    Status = c.Status,
                    DataAbertura = c.DataAbertura,
                    DataAtualizacao = c.DataAtualizacao,
                    NomeUsuario = c.Usuario != null ? c.Usuario.Nome : null
                })
                .FirstOrDefaultAsync();

            if (chamado == null)
            {
                return NotFound(new { message = "Chamado não encontrado" });
            }

            return Ok(chamado);
        }

        [HttpGet("usuario/{idUsuario}")]
        public async Task<ActionResult<IEnumerable<ChamadoDTO>>> GetChamadosByUsuario(int idUsuario)
        {
            var chamados = await _context.Chamados
                .Include(c => c.Usuario)
                .Where(c => c.IdUsuario == idUsuario)
                .OrderByDescending(c => c.DataAbertura)
                .Select(c => new ChamadoDTO
                {
                    Id = c.Id,
                    IdUsuario = c.IdUsuario,
                    Titulo = c.Titulo,
                    Descricao = c.Descricao,
                    Categoria = c.Categoria,
                    Status = c.Status,
                    DataAbertura = c.DataAbertura,
                    DataAtualizacao = c.DataAtualizacao,
                    NomeUsuario = c.Usuario != null ? c.Usuario.Nome : null
                })
                .ToListAsync();

            return Ok(chamados);
        }

        [HttpPost]
        public async Task<ActionResult<ChamadoDTO>> CreateChamado([FromBody] CreateChamadoDTO request)
        {
            var userId = GetCurrentUserId();

            var chamado = new Chamado
            {
                IdUsuario = userId,
                Titulo = request.Titulo,
                Descricao = request.Descricao,
                Categoria = request.Categoria,
                Status = "Aberto",
                DataAbertura = DateTime.UtcNow,
                DataAtualizacao = DateTime.UtcNow
            };

            _context.Chamados.Add(chamado);
            await _context.SaveChangesAsync();

            var chamadoDTO = new ChamadoDTO
            {
                Id = chamado.Id,
                IdUsuario = chamado.IdUsuario,
                Titulo = chamado.Titulo,
                Descricao = chamado.Descricao,
                Categoria = chamado.Categoria,
                Status = chamado.Status,
                DataAbertura = chamado.DataAbertura,
                DataAtualizacao = chamado.DataAtualizacao
            };

            return CreatedAtAction(nameof(GetChamado), new { id = chamado.Id }, chamadoDTO);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateChamado(int id, [FromBody] UpdateChamadoDTO request)
        {
            var chamado = await _context.Chamados.FindAsync(id);

            if (chamado == null)
            {
                return NotFound(new { message = "Chamado não encontrado" });
            }

            if (!string.IsNullOrEmpty(request.Titulo))
                chamado.Titulo = request.Titulo;

            if (!string.IsNullOrEmpty(request.Descricao))
                chamado.Descricao = request.Descricao;

            if (request.Categoria != null)
                chamado.Categoria = request.Categoria;

            if (!string.IsNullOrEmpty(request.Status))
                chamado.Status = request.Status;

            chamado.DataAtualizacao = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteChamado(int id)
        {
            var chamado = await _context.Chamados.FindAsync(id);

            if (chamado == null)
            {
                return NotFound(new { message = "Chamado não encontrado" });
            }

            _context.Chamados.Remove(chamado);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
