using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrabalhoPim4API.Models
{
    [Table("chamados")]
    public class Chamado
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("titulo")]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        [Column("descricao")]
        public string Descricao { get; set; } = string.Empty;

        [MaxLength(50)]
        [Column("categoria")]
        public string? Categoria { get; set; }

        [MaxLength(20)]
        [Column("status")]
        public string Status { get; set; } = "Aberto";

        [Column("data_abertura")]
        public DateTime DataAbertura { get; set; } = DateTime.UtcNow;

        [Column("data_atualizacao")]
        public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;

        // Relacionamentos
        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }

        public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
        public ICollection<Anexo> Anexos { get; set; } = new List<Anexo>();
    }
}
