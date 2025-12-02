using System.ComponentModel.DataAnnotations;

namespace TrabalhoPim4API.DTOs
{
    public class ComentarioDTO
    {
        public int Id { get; set; }
        public int IdChamado { get; set; }
        public int IdUsuario { get; set; }
        public string Texto { get; set; } = string.Empty;
        public DateTime DataHora { get; set; }
        public string? NomeUsuario { get; set; }
    }

    public class CreateComentarioDTO
    {
        [Required(ErrorMessage = "Texto é obrigatório")]
        public string Texto { get; set; } = string.Empty;
    }
}
