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
        List<Matricula> matriculas = new List<Matricula>();
        try
        {
            Connection.Open();
            string query = "select codigo, RA_Aluno, ano, semestre, situacao from matricula";
            using (SqlCommand command = new SqlCommand(query, Connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    matriculas.Add(new Matricula
                    {
                        codigo = reader.GetInt32(0),
                        RA_Aluno = reader.GetString(1),
                        ano = reader.GetInt16(2),
                        semestre = reader.GetInt16(3),
                        situacao = reader.GetString(4)
                    });
                }
            }

            if (matriculas.Count > 0)
            {
                ExibirMatriculas(matriculas);
            }
            else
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

    public void ExibirMatriculas(List<Matricula> matriculas)
    {
        string cabecalho = Utils.Coluna("CÓDIGO", 10) + Utils.Coluna("RA ALUNO", 12) + Utils.Coluna("ANO", 6) + Utils.Coluna("SEMESTRE", 10) + Utils.Coluna("SITUAÇÃO", 12);
        Console.WriteLine(cabecalho);
        Console.WriteLine(new string('-', cabecalho.Length));

        foreach (Matricula matricula in matriculas)
        {
            Console.WriteLine(Utils.Coluna(matricula.codigo.ToString(), 10) + Utils.Coluna(matricula.RA_Aluno, 12) +
                              Utils.Coluna(matricula.ano.ToString(), 6) + Utils.Coluna(matricula.semestre.ToString(), 10) +
                              Utils.Coluna(matricula.situacao, 12));
        }
    }

    public bool PesquisarMatricula(string codigo)
    {
        try
        {
            Connection.Open();
            string query = "select codigo, RA_Aluno, ano, semestre, situacao from matricula where codigo = @codigo";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                command.Parameters.Add(new SqlParameter("@codigo", SqlDbType.Int)).Value = int.Parse(codigo);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Matricula matricula = new Matricula
                        {
                            codigo = reader.GetInt32(0),
                            RA_Aluno = reader.GetString(1),
                            ano = reader.GetInt32(2),
                            semestre = reader.GetInt32(3),
                            situacao = reader.GetString(4)
                        };
                        ExibirMatriculas(new List<Matricula> { matricula });
                        return true;
                    }
                    Console.WriteLine("\nMatrícula não encontrada.");
                    return false;
                }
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

