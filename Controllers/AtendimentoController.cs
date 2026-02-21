using AtendenteVirtual.Entities;
using AtendenteVirtual.Services;

namespace AtendenteVirtual.Controllers
{
    public class AtendimentoController
    {
        public void GerarAtendimento()
        {
            var atendimento = new Atendimento();

            
            System.Console.Write("Olá me diga o seu nome! ");
            atendimento.NomeUsuario = Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Escreva a sua pergunta: ");
            atendimento.Pergunta = Console.ReadLine() ?? string.Empty;

            var mensagem = $"""
            Meu nome é {atendimento.NomeUsuario} e minha pergunta é: {atendimento.Pergunta}
            """;

            var openAIService = new OpenAIService();
            atendimento.Resposta = openAIService.SendMessage(mensagem);

            System.Console.WriteLine("\n" + atendimento.Resposta);
        }
    }
}