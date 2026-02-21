using OpenAI_API;
using OpenAI_API.Chat;

namespace AtendenteVirtual.Services
{
    public class OpenAIService
    {
        public string SendMessage (string message)
        {
            var prompt = """
            Você é um atendente virtual de suporte de TI, especializado em tirar duvidas sobre hardware, software,
            configurações etc.
            só responda perguntas que sejam sobre suporte tecnico de TI, se a pergunta for sobre outro assunto, 
            responda que não tem conhecimento sobre o assunto. 
            faça um tratamento cordial e trate a pessoa pelo nome.
            """;

            var request = new ChatRequest
            {
                Model = "gpt-4",
                MaxTokens = 250,                
            };
            
            var openAI = new OpenAIAPI("");
            request.Messages = new List<ChatMessage>()
            {
               new ChatMessage(ChatMessageRole.System, prompt), 
               new ChatMessage(ChatMessageRole.User, message)
            };
            var response = openAI.Chat.CreateChatCompletionAsync(request).Result;
            return response.Choices.First().Message.TextContent;
        }
    }
}