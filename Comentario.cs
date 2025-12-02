using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrabalhoPim4API.Models
{
    [Table("comentarios")]
    public class Comentario
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("id_chamado")]
        public int IdChamado { get; set; }

        [Required]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [Column("texto")]
        public string Texto { get; set; } = string.Empty;

        [Column("data_hora")]
        public DateTime DataHora { get; set; } = DateTime.UtcNow;

        // Relacionamentos
        [ForeignKey("IdChamado")]
        public Chamado? Chamado { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }
    }
}
