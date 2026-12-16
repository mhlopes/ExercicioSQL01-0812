using Universidade.Models;
using Universidade.Repository;

AlunoRepository repositorio = new AlunoRepository();
string opcao;

do
{
    Console.WriteLine("1 - Inserir aluno");
    Console.WriteLine("2 - Buscar alunos");
    Console.WriteLine("0 - Sair\n");
    Console.Write("Opção: ");
    opcao = Console.ReadLine() ?? "";

    if (opcao == "1")
    {
        CadastrarAluno(repositorio);
        Console.ReadKey();
        Console.Clear();
    }
    if (opcao == "2")
    {
        repositorio.BuscarAlunos();
        Console.ReadKey();
        Console.Clear();
    }
    else if (opcao != "0")
    {
        Console.WriteLine("Opção inválida.");
    }
}
while (opcao != "0");

static void CadastrarAluno(AlunoRepository repositorio)
{
    Aluno aluno = new Aluno();

    aluno.RA = long.Parse(LerCampo("RA: "));
    aluno.Nome = LerCampo("Nome: ");
    aluno.CPF = LerCampo("CPF: ");
    aluno.Telefones = LerTelefones();

    Console.WriteLine(repositorio.InserirAluno(aluno)
        ? "Aluno cadastrado com sucesso."
        : "Não foi possível cadastrar o aluno.");

}

static string LerCampo(string mensagem)
{
    string valor;

    do
    {
        Console.Write(mensagem);
        valor = (Console.ReadLine() ?? "").Trim();

        if (valor == "")
        {
            Console.WriteLine("Campo obrigatório.");
        }
    }
    while (valor == "");

    return valor;
}

static List<Telefone> LerTelefones()
{
    List<Telefone> telefones = new List<Telefone>();
    string numero;

    Console.WriteLine("Digite os telefones (Enter vazio para terminar).");

    do
    {
        Console.Write("Telefone: ");
        numero = (Console.ReadLine() ?? "").Trim();

        if (numero != "")
        {
            Telefone telefone = new Telefone();
            telefone.Numero = long.Parse(numero);
            telefone.Tipo = LerCampo("Tipo: ");
            telefones.Add(telefone);
        }
    }
    while (numero != "");

    return telefones;
}
