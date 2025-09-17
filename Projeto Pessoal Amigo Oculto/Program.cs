using Projeto_Pessoal_Amigo_Oculto;
using System;
using System.ComponentModel.Design;

Console.WriteLine("Este é o melhor sorteador para um Amigo Oculto ");
Console.WriteLine("Desenvolvido por Joan Cauuhtemoc");
Console.WriteLine("[1] - Adicionar participante.");
Console.WriteLine("[2] - Remover Participante.");
Console.WriteLine("[3] - Ver a lista de participantes.");
Console.WriteLine("[4] - Sortear.");
Console.WriteLine("[5] - Sair.");

string opcaoSelecionada = Console.ReadLine();
if (int.TryParse(opcaoSelecionada, out int opcao))
{
    if (opcao == 1)
    {
        Console.WriteLine("Digite O nome do participante:");
        string Nome = Console.ReadLine();
        Console.WriteLine("Participante " + Nome + " Adicionado com sucesso!");
        Participante participante = new Participante();
        participante.nome = Nome;
        Participante.Add(participante);

    }
    else if (opcao == 2)
    {
        Console.WriteLine("Digite o nome do participante que deseja remover:");
        string nome = Console.ReadLine();
        Console.WriteLine("Participante " + nome + " removido com sucesso!");
    }
    else if (opcao == 3)
        Console.WriteLine("Lista de Participantes: ");
   
    
}