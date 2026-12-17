using Microsoft.Data.SqlClient;
using System.Data;
using universidade.Models;
using Universidade.Data;
using Universidade.Models;
using universidade.Repository;

namespace universidade.Repository;

public class MatriculaRepository
{
    Utils Utils = new Utils();
    public SqlConnection Connection { get; }

    public MatriculaRepository()
    {
        Connection = ConnectionDB.CreateConnection();
    }

    public void CadastrarMatricula(MatriculaRepository repositorio)
    {
        Matricula matricula = new Matricula();

        matricula.RA_Aluno = Utils.LerCampo("RA do Aluno (10 caracteres): ");
        matricula.ano = int.Parse(Utils.LerCampo("Ano: "));
        matricula.semestre = int.Parse(Utils.LerCampo("Semestre: "));

        Console.WriteLine(repositorio.InserirMatricula(matricula)
            ? "Matrícula cadastrada com sucesso."
            : "Não foi possível cadastrar a matrícula.");
    }

    public bool InserirMatricula(Matricula matricula)
    {
        try
        {
            Connection.Open();
            string query = "insert into matricula (ra_aluno, ano, semestre) values (@ra_aluno, @ano, @semestre)";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                command.Parameters.Add(new SqlParameter("@ra_aluno", SqlDbType.NVarChar, 10)).Value = matricula.RA_Aluno;
                command.Parameters.Add(new SqlParameter("@ano", SqlDbType.SmallInt)).Value = matricula.ano;
                command.Parameters.Add(new SqlParameter("@semestre", SqlDbType.SmallInt)).Value = matricula.semestre;
                return command.ExecuteNonQuery() > 0;
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            Console.ReadKey();
            Console.Clear();
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }

    public bool BuscarTodasMatriculas()
    {
        int quantidade = 0;
        int codigoAtual = 0;
        string raAtual = "";
        string nomeAtual = "";
        short anoAtual = 0;
        short semestreAtual = 0;
        string situacaoAtual = "";
        List<string> disciplinas = new List<string>();
        try
        {
            Connection.Open();
            string query = "select m.ra_aluno, a.nome, m.codigo, m.ano, m.semestre, m.situacao, d.nome " +
                           "from matricula m " +
                           "inner join aluno a on m.ra_aluno = a.ra " +
                           "left join disciplina_matricula dm on m.codigo = dm.codigo_matricula " +
                           "left join disciplina d on dm.sigla_disciplina = d.sigla " +
                           "order by m.ra_aluno, m.codigo, d.nome";
            using (SqlCommand command = new SqlCommand(query, Connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    int codigo = reader.GetInt32(2);
                    if (codigoAtual != 0 && codigo != codigoAtual)
                    {
                        ExibirMatricula(quantidade, raAtual, nomeAtual, codigoAtual, anoAtual, semestreAtual, situacaoAtual, disciplinas);
                        quantidade++;
                        disciplinas.Clear();
                    }

                    if (codigo != codigoAtual)
                    {
                        codigoAtual = codigo;
                        raAtual = reader.GetString(0);
                        nomeAtual = reader.GetString(1);
                        anoAtual = reader.GetInt16(3);
                        semestreAtual = reader.GetInt16(4);
                        situacaoAtual = reader.GetString(5);
                    }

                    if (!reader.IsDBNull(6))
                    {
                        disciplinas.Add(reader.GetString(6));
                    }
                }
            }

            if (codigoAtual != 0)
            {
                ExibirMatricula(quantidade, raAtual, nomeAtual, codigoAtual, anoAtual, semestreAtual, situacaoAtual, disciplinas);
                quantidade++;
            }

            if (quantidade == 0)
            {
                Console.WriteLine("\nNenhuma matrícula encontrada.");
            }
            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            Console.ReadKey();
            Console.Clear();
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }

    public bool PesquisarMatricula(string codigo)
    {
        int quantidade = 0;
        string ra = "";
        string nomeAluno = "";
        int codigoMatricula = 0;
        short ano = 0;
        short semestre = 0;
        string situacao = "";
        List<string> disciplinas = new List<string>();
        try
        {
            Connection.Open();
            string query = "select m.codigo, m.ra_aluno, a.nome, m.ano, m.semestre, m.situacao, d.nome " +
                           "from matricula m " +
                           "inner join aluno a on m.ra_aluno = a.ra " +
                           "left join disciplina_matricula dm on m.codigo = dm.codigo_matricula " +
                           "left join disciplina d on dm.sigla_disciplina = d.sigla " +
                           "where m.codigo = @codigo " +
                           "order by d.nome";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                command.Parameters.Add(new SqlParameter("@codigo", SqlDbType.Int)).Value = int.Parse(codigo);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (quantidade == 0)
                        {
                            codigoMatricula = reader.GetInt32(0);
                            ra = reader.GetString(1);
                            nomeAluno = reader.GetString(2);
                            ano = reader.GetInt16(3);
                            semestre = reader.GetInt16(4);
                            situacao = reader.GetString(5);
                        }

                        quantidade++;
                        if (!reader.IsDBNull(6))
                        {
                            disciplinas.Add(reader.GetString(6));
                        }
                    }
                }
            }

            if (quantidade == 0)
            {
                Console.WriteLine("\nMatrícula não encontrada.");
                return false;
            }

            ExibirMatricula(0, ra, nomeAluno, codigoMatricula, ano, semestre, situacao, disciplinas);
            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            Console.ReadKey();
            Console.Clear();
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }

    private void ExibirMatricula(int quantidade, string ra, string nomeAluno, int codigo, short ano, short semestre,
        string situacao, List<string> disciplinas)
    {
        if (quantidade == 0)
        {
            string cabecalho = Utils.Coluna("RA", 10) + Utils.Coluna("NOME", 24) + Utils.Coluna("CÓDIGO", 8) +
                               Utils.Coluna("ANO", 5) + Utils.Coluna("SEM.", 5) + Utils.Coluna("SITUAÇÃO", 14) +
                               Utils.Coluna("DISCIPLINAS", 40);
            Console.WriteLine(cabecalho);
            Console.WriteLine(new string('-', cabecalho.Length));
        }

        string nomesDisciplinas = disciplinas.Count == 0 ? "-" : string.Join(", ", disciplinas);
        Console.WriteLine(Utils.Coluna(ra, 10) + Utils.Coluna(nomeAluno, 24) + Utils.Coluna(codigo.ToString(), 8) +
                          Utils.Coluna(ano.ToString(), 5) + Utils.Coluna(semestre.ToString(), 5) +
                          Utils.Coluna(situacao, 14) + Utils.Coluna(nomesDisciplinas, 40));
    }

    public void EditarMatricula(MatriculaRepository repositorio)
    {
        Matricula matricula = new Matricula();

        matricula.codigo = int.Parse(Utils.LerCampo("Código (Matrícula a editar): "));
        matricula.RA_Aluno = Utils.LerCampo("RA do Aluno (10 caracteres): ");
        matricula.ano = int.Parse(Utils.LerCampo("Ano: "));
        matricula.semestre = int.Parse(Utils.LerCampo("Semestre: "));
        matricula.situacao = Utils.LerCampo("Situação: ");

        Console.WriteLine(repositorio.AtualizarMatricula(matricula)
            ? "Matrícula atualizada com sucesso."
            : "Não foi possível atualizar a matrícula.");
    }

    public bool AtualizarMatricula(Matricula matricula)
    {
        try
        {
            Connection.Open();
            string query = "update matricula set ra_aluno = @ra_aluno, ano = @ano, semestre = @semestre, situacao = @situacao where codigo = @codigo";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                command.Parameters.Add(new SqlParameter("@codigo", SqlDbType.Int)).Value = matricula.codigo;
                command.Parameters.Add(new SqlParameter("@ra_aluno", SqlDbType.NVarChar, 10)).Value = matricula.RA_Aluno;
                command.Parameters.Add(new SqlParameter("@ano", SqlDbType.SmallInt)).Value = matricula.ano;
                command.Parameters.Add(new SqlParameter("@semestre", SqlDbType.SmallInt)).Value = matricula.semestre;
                command.Parameters.Add(new SqlParameter("@situacao", SqlDbType.VarChar, 20)).Value = matricula.situacao;
                return command.ExecuteNonQuery() > 0;
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            Console.ReadKey();
            Console.Clear();
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }

    public void ExcluirMatricula()
    {
        try
        {
            Connection.Open();
            using (SqlTransaction transacao = Connection.BeginTransaction())
            {
                string codigo = Utils.LerCampo("Código (Matrícula a excluir): ");
                using (SqlCommand command = new SqlCommand("delete from disciplina_matricula where codigo_matricula = @codigo", Connection, transacao))
                {
                    command.Parameters.Add(new SqlParameter("@codigo", SqlDbType.Int)).Value = int.Parse(codigo);
                    command.ExecuteNonQuery();
                }

                int linhasAfetadas;
                using (SqlCommand command = new SqlCommand("delete from matricula where codigo = @codigo", Connection, transacao))
                {
                    command.Parameters.Add(new SqlParameter("@codigo", SqlDbType.Int)).Value = int.Parse(codigo);
                    linhasAfetadas = command.ExecuteNonQuery();
                }

                transacao.Commit();
                Console.WriteLine(linhasAfetadas > 0
                    ? "Matrícula excluída com sucesso."
                    : "Matrícula não encontrada.");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine("Não foi possível excluir a matrícula: " + ex.Message);
        }
        finally
        {
            Connection.Close();
        }
    }
}

