using System.ComponentModel.DataAnnotations;

namespace GestaoVoluntariado.Models
{
    public enum StatusInscricao
    {
        Pendente,
        Aprovado,
        Recusado
    }

    public class Inscricao
    {
        public int Id { get; set; }
        
        public DateTime DataInscricao { get; set; }
        
        public StatusInscricao Status { get; set; } = StatusInscricao.Pendente;
        
        // Chave estrangeira para o Programa
        public int ProgramaId { get; set; }
        public ProgramaVoluntariado Programa { get; set; }
        
        // Chave estrangeira para o Voluntário
        public string UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
    }
}
