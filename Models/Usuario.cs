using Microsoft.AspNetCore.Identity;

namespace PowerFit.Models
{
    public class Usuario : IdentityUser
    {
        public string NomeCompleto { get; set; } = string.Empty;
        public byte[]? FotoPerfil { get; set; }
        public DateTime DataCadastro { get; set; } = DateTime.Now;
        public string? Bio { get; set; }

        public string? Telefone { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string? Cpf { get; set; }
        public string? ContatoEmergencia { get; set; }
        public string? ObservacoesMedicas { get; set; }
        public PlanoMembro Plano { get; set; } = PlanoMembro.Basico;
        public DateTime? DataVencimento { get; set; }
        public decimal? Altura { get; set; }
        public decimal? Peso { get; set; }
        public string? Objetivo { get; set; }
        public bool Ativo { get; set; } = true;
    }
}
