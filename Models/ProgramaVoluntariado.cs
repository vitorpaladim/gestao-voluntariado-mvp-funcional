using System.ComponentModel.DataAnnotations;

namespace GestaoVoluntariado.Models
{
    public class ProgramaVoluntariado
    {
        public int Id { get; set; }
        
        [Required]
        public string Titulo { get; set; }
        
        public string Descricao { get; set; }
        
        public string Local { get; set; }
        
        public DateTime DataInicio { get; set; }
        
        public DateTime DataFim { get; set; }
        
        public int Vagas { get; set; }
        
        // Chave estrangeira para a ONG
        public int ONGId { get; set; }
        public ONG ONG { get; set; }
        
        public ICollection<Inscricao> Inscricoes { get; set; }
    }
}
