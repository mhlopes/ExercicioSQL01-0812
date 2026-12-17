using universidade.Models;
using universidade.Repository;

Utils utils = new Utils();
AlunoRepository repositorioAluno = new AlunoRepository();
DisciplinaRepository repositorioDisciplina = new DisciplinaRepository();
MatriculaRepository repositorioMatricula = new MatriculaRepository();
DisciplinaMatriculaRepository repositorioDisciplinaMatricula = new DisciplinaMatriculaRepository();
string modulo;

do
{
    Console.WriteLine("1 - Módulo de aluno");
    Console.WriteLine("2 - Módulo de disciplina");
    Console.WriteLine("3 - Módulo de matrícula");
    Console.WriteLine("4 - Módulo de vínculo disciplina-matrícula");
    Console.WriteLine("0 - Sair\n");
    Console.Write("Opção: ");
    modulo = Console.ReadLine() ?? "";
    Console.Clear();

    if (modulo == "1")
    {
        string opcao;
        do
        {
            Console.WriteLine("1 - Inserir aluno");
            Console.WriteLine("2 - Exibir todos os alunos");
            Console.WriteLine("3 - Pesquisar aluno (RA)");
            Console.WriteLine("4 - Atualizar aluno");
            Console.WriteLine("5 - Excluir aluno");
            Console.WriteLine("0 - Voltar ao menu anterior\n");
            Console.Write("Opção: ");
            opcao = Console.ReadLine() ?? "";

            if (opcao == "1")
            {
                repositorioAluno.CadastrarAluno(repositorioAluno);
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "2")
            {
                repositorioAluno.BuscarTodosAlunos();
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "3")
            {
                string ra = utils.LerCampo("RA do aluno a pesquisar: ");
                repositorioAluno.PesquisarAluno(ra);
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "4")
            {
                repositorioAluno.EditarAluno(repositorioAluno);
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "5")
            {
                repositorioAluno.ExcluirAluno();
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
        Console.Clear();
    }
    else if (modulo == "2")
    {
        string opcao;
        do
        {
            Console.WriteLine("1 - Inserir disciplina");
            Console.WriteLine("2 - Exibir todas as disciplinas");
            Console.WriteLine("3 - Pesquisar disciplina (sigla)");
            Console.WriteLine("4 - Atualizar disciplina");
            Console.WriteLine("5 - Excluir disciplina");
            Console.WriteLine("0 - Voltar ao menu anterior\n");
            Console.Write("Opção: ");
            opcao = Console.ReadLine() ?? "";

            if (opcao == "1")
            {
                repositorioDisciplina.CadastrarDisciplina(repositorioDisciplina);
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "2")
            {
                repositorioDisciplina.BuscarTodasDisciplinas();
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "3")
            {
                string sigla = utils.LerCampo("Sigla da disciplina a pesquisar: ");
                repositorioDisciplina.PesquisarDisciplina(sigla);
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "4")
            {
                repositorioDisciplina.EditarDisciplina(repositorioDisciplina);
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "5")
            {
                repositorioDisciplina.ExcluirDisciplina();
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
        Console.Clear();
    }
    else if (modulo == "3")
    {
        string opcao;
        do
        {
            Console.WriteLine("1 - Inserir matrícula");
            Console.WriteLine("2 - Exibir todas as matrículas");
            Console.WriteLine("3 - Pesquisar matrícula (código)");
            Console.WriteLine("4 - Atualizar matrícula");
            Console.WriteLine("5 - Excluir matrícula");
            Console.WriteLine("0 - Voltar ao menu anterior\n");
            Console.Write("Opção: ");
            opcao = Console.ReadLine() ?? "";
            if (opcao == "1")
            {
                repositorioMatricula.CadastrarMatricula(repositorioMatricula);
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "2")
            {
                repositorioMatricula.BuscarTodasMatriculas();
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "3")
            {
                string codigo = utils.LerCampo("Código da matrícula a pesquisar: ");
                repositorioMatricula.PesquisarMatricula(codigo);
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "4")
            {
                repositorioMatricula.EditarMatricula(repositorioMatricula);
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "5")
            {
                repositorioMatricula.ExcluirMatricula();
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
        Console.Clear();
    }
    else if (modulo == "4")
    {
        string opcao;
        do
        {
            int quantidadeVinculosParaSubstitutiva = repositorioDisciplinaMatricula.QuantidadeVinculosParaSubstitutiva();
            Console.WriteLine("1 - Vincular disciplina a matrícula");
            Console.WriteLine("2 - Exibir todos os vínculos");
            Console.WriteLine("3 - Exibir disciplinas de uma matrícula");
            Console.WriteLine("4 - Atualizar faltas de uma disciplina");
            Console.WriteLine("5 - Inserir ou atualizar nota");
            if (quantidadeVinculosParaSubstitutiva > 0)
            {
                Console.WriteLine("6 - Inserir nota substitutiva");
            }
            Console.WriteLine("0 - Voltar ao menu anterior\n");
            Console.Write("Opção: ");
            opcao = Console.ReadLine() ?? "";

            if (opcao == "1")
            {
                repositorioDisciplinaMatricula.CadastrarVinculo();
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "2")
            {
                repositorioDisciplinaMatricula.BuscarTodosVinculos();
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "3")
            {
                int codigoMatricula = int.Parse(utils.LerCampo("Código da matrícula: "));
                repositorioDisciplinaMatricula.PesquisarVinculosMatricula(codigoMatricula);
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "4")
            {
                repositorioDisciplinaMatricula.AtualizarFaltas();
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "5")
            {
                repositorioDisciplinaMatricula.InserirNota();
                Console.ReadKey();
                Console.Clear();
            }
            else if (opcao == "6" && quantidadeVinculosParaSubstitutiva > 0)
            {
                repositorioDisciplinaMatricula.InserirSubstitutiva();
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
        Console.Clear();
    }
    else if (modulo != "0")
    {
        Console.WriteLine("\nOpção inválida.");
        Console.ReadKey();
        Console.Clear();
    }
}
while (modulo != "0");
