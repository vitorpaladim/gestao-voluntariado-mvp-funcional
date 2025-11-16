using System.ComponentModel.DataAnnotations;

namespace GestaoVoluntariado.Models
{
    public class ONG
    {
        public int Id { get; set; }
        
        [Required]
        public string Nome { get; set; }
        
        public string Descricao { get; set; }
        
        // Chave estrangeira para o usuário Identity
        public string UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
        
        public ICollection<ProgramaVoluntariado> Programas { get; set; }
    }
}
