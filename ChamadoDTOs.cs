using System.ComponentModel.DataAnnotations;

namespace TrabalhoPim4API.DTOs
{
    public class ChamadoDTO
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string? Categoria { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime DataAbertura { get; set; }
        public DateTime DataAtualizacao { get; set; }
        public string? NomeUsuario { get; set; }
    }

    public class CreateChamadoDTO
    {
        [Required(ErrorMessage = "Título é obrigatório")]
        [MaxLength(200)]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrição é obrigatória")]
        public string Descricao { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Categoria { get; set; }
    }

    public class UpdateChamadoDTO
    {
        [MaxLength(200)]
        public string? Titulo { get; set; }

        public string? Descricao { get; set; }

        [MaxLength(50)]
        public string? Categoria { get; set; }

        [MaxLength(20)]
        public string? Status { get; set; }
    }
}
