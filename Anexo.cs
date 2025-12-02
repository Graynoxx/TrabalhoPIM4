using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrabalhoPim4API.Models
{
    [Table("anexos")]
    public class Anexo
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("id_chamado")]
        public int IdChamado { get; set; }

        [MaxLength(255)]
        [Column("nome_arquivo")]
        public string? NomeArquivo { get; set; }

        [MaxLength(500)]
        [Column("caminho_arquivo")]
        public string? CaminhoArquivo { get; set; }

        [MaxLength(100)]
        [Column("tipo_mime")]
        public string? TipoMime { get; set; }

        [Column("tamanho")]
        public int? Tamanho { get; set; }

        [Column("data_upload")]
        public DateTime DataUpload { get; set; } = DateTime.UtcNow;

        // Relacionamento
        [ForeignKey("IdChamado")]
        public Chamado? Chamado { get; set; }
    }
}
