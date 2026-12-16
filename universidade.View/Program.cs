using Universidade.Models;
using Universidade.Repository;

AlunoRepository repositorio = new AlunoRepository();
string opcao;

do
{
    Console.WriteLine("1 - Inserir aluno");
    Console.WriteLine("2 - Exibir todos os alunos");
    Console.WriteLine("3 - Pesquisar aluno (RA)");
    Console.WriteLine("4 - Atualizar aluno");
    Console.WriteLine("5 - Excluir aluno");
    Console.WriteLine("0 - Sair\n");
    Console.Write("Opção: ");
    opcao = Console.ReadLine() ?? "";

    if (opcao == "1")
    {
        repositorio.CadastrarAluno(repositorio);
        Console.ReadKey();
        Console.Clear();
    }
    if (opcao == "2")
    {
        repositorio.BuscarTodosAlunos();
        Console.ReadKey();
        Console.Clear();
    }
    if(opcao == "3")
    {
        long ra = long.Parse(repositorio.LerCampo("RA do aluno a pesquisar: "));
        repositorio.PesquisarAluno(ra);
        Console.ReadKey();
        Console.Clear();
    }
    if (opcao == "4")
    {
        repositorio.EditarAluno(repositorio);
        Console.ReadKey();
        Console.Clear();
    }
    if (opcao == "5")
    {
        repositorio.ExcluirAluno();
        Console.ReadKey();
        Console.Clear();
    }
    else if (opcao != "0")
    {
        Console.WriteLine("\nOpção inválida.");
        Console.ReadKey();
        Console.Clear();
    }
}
while (opcao != "0");