using Microsoft.AspNetCore.Identity;

namespace GestaoVoluntariado.Models
{
    public class Usuario : IdentityUser
    {
        public bool IsONG { get; set; } = false;
        
        public string NomeCompleto { get; set; }
        
        public string Telefone { get; set; }
        
        public ICollection<Inscricao> Inscricoes { get; set; }
    }
}
