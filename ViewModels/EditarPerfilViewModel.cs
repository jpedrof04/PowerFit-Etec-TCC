using System.ComponentModel.DataAnnotations;

namespace PowerFit.ViewModels
{
    public class EditarPerfilViewModel
    {
        [Required(ErrorMessage = "O nome completo é obrigatorio!.")]
        [StringLength(200)]
        [Display(Name = "Nome completo")]
        public string NomeCompleto { get; set; } = string.Empty;

        public string? Bio { get; set; }
        public IFormFile? FotoArquivo { get; set; }
        public byte[]? FotoAtual { get; set; }

        [Display(Name = "Telefone")]
        public string? Telefone { get; set; }

        [Display(Name = "Data de Nascimento")]
        public DateTime? DataNascimento { get; set; }

        [Display(Name = "CPF")]
        public string? Cpf { get; set; }

        [Display(Name = "Contato de Emergência")]
        public string? ContatoEmergencia { get; set; }

        [Display(Name = "Observações Médicas")]
        public string? ObservacoesMedicas { get; set; }

        [Display(Name = "Altura (m)")]
        public decimal? Altura { get; set; }

        [Display(Name = "Peso (kg)")]
        public decimal? Peso { get; set; }

        [Display(Name = "Objetivo")]
        public string? Objetivo { get; set; }
    }
}
