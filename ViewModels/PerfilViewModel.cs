using PowerFit.Models;

namespace PowerFit.ViewModels
{
    public class PerfilViewModel
    {
        public string NomeCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public byte[]? FotoPerfil { get; set; }
        public DateTime DataCadastro { get; set; }
        public string Perfil { get; set; } = string.Empty;

        public string? Telefone { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string? Cpf { get; set; }
        public string? ContatoEmergencia { get; set; }
        public string? ObservacoesMedicas { get; set; }
        public PlanoMembro Plano { get; set; }
        public DateTime? DataVencimento { get; set; }
        public decimal? Altura { get; set; }
        public decimal? Peso { get; set; }
        public string? Objetivo { get; set; }
        public bool Ativo { get; set; }
    }
}
