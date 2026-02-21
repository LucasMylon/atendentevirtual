using System.ComponentModel.DataAnnotations;

namespace AtendenteVirtual.Entities
{
    public class Atendimento
    {
        public int Id { get; set; }
        public DateTime DataHora { get; set; } = DateTime.Now;

        [MinLength(3, ErrorMessage = "Por favor, informe o nome do usuário com pelo menos 3 caracteres")]
        [Required(ErrorMessage = "POR FAVOR, INFORME O NOME DO USUÁRIO.")]
        public string NomeUsuario { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Por favor Informe no máximo 500 caracteres")]
        [Required(ErrorMessage = "POR FAVOR, INFORME A PERGUNTA DO USUÁRIO.")]
        public string Pergunta { get; set; } = string.Empty;

        public string Resposta { get; set; } = string.Empty;
    }
}