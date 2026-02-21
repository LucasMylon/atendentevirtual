using AtendenteVirtual.Controllers;


System.Console.WriteLine("\n Seja bem vindo ao atendente de suporte de TI");

var atendimentoController = new AtendimentoController();

atendimentoController.GerarAtendimento();
Console.ReadKey();