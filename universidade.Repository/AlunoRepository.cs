using Microsoft.Data.SqlClient;
using System.Data;
using universidade.Models;
using Universidade.Data;
using Universidade.Models;

namespace universidade.Repository;

public class AlunoRepository
{
    Utils Utils = new Utils();
    public SqlConnection Connection { get; }

    public AlunoRepository()
    {
        Connection = ConnectionDB.CreateConnection();
    }

    public void CadastrarAluno(AlunoRepository repositorio)
    {
        Aluno aluno = new Aluno();

        aluno.RA = Utils.LerCampo("RA: ");
        aluno.Nome = Utils.LerCampo("Nome: ");
        aluno.CPF = Utils.LerCampo("CPF: ");
        aluno.Telefones = LerTelefones();

        Console.WriteLine(repositorio.InserirAluno(aluno)
            ? "Aluno cadastrado com sucesso."
            : "Não foi possível cadastrar o aluno.");
    }

    public bool InserirAluno(Aluno aluno)
    {
        using (SqlCommand command = new SqlCommand())
        {
            try
            {
                Connection.Open();

                using (SqlTransaction transacao = Connection.BeginTransaction())
                {
                    command.Connection = Connection;
                    command.Transaction = transacao;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "sp_inserir_aluno";

                    command.Parameters.Add(new SqlParameter("@ra", SqlDbType.NVarChar, 10)).Value = aluno.RA;
                    command.Parameters.Add(new SqlParameter("@nome", SqlDbType.VarChar, 50)).Value = aluno.Nome;
                    command.Parameters.Add(new SqlParameter("@cpf", SqlDbType.NVarChar, 11)).Value = aluno.CPF;

                    command.ExecuteNonQuery();

                    command.CommandText = "SP_InserirFoneAluno";

                    foreach (Telefone telefone in aluno.Telefones)
                    {
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@pRA_Aluno", SqlDbType.NVarChar, 10)).Value = aluno.RA;
                        command.Parameters.Add(new SqlParameter("@pFone", SqlDbType.NVarChar, 11)).Value = telefone.Numero;
                        command.Parameters.Add(new SqlParameter("@tipo", SqlDbType.VarChar, 20)).Value = telefone.Tipo;

                        command.ExecuteNonQuery();
                    }

                    transacao.Commit();
                    return true;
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
    }

    public bool BuscarTodosAlunos()
    {
        List<Aluno> alunos = new List<Aluno>();
        try
        {
            Connection.Open();
            string query = "select aluno.ra, aluno.nome, aluno.cpf, fone.telefone, fone.tipo from Aluno aluno left join fone_aluno fone on aluno.ra = fone.ra_aluno";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string raAluno = reader.GetString(0);
                        Aluno? aluno = alunos.FirstOrDefault(a => a.RA == raAluno);
                        if (aluno == null)
                        {
                            aluno = new Aluno
                            {
                                RA = raAluno,
                                Nome = reader.GetString(1),
                                CPF = reader.GetString(2),
                                Telefones = new List<Telefone>()
                            };
                            alunos.Add(aluno);
                        }
                        if (!reader.IsDBNull(3))
                        {
                            aluno.Telefones.Add(new Telefone
                            {
                                Numero = reader.GetString(3),
                                Tipo = reader.GetString(4)
                            });
                        }
                    }
                }
            }
            if (alunos.Count > 0)
            {
                ExibirAlunos(alunos);
            }
            else
            {
                Console.WriteLine("\nNenhum aluno encontrado.");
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

    public bool PesquisarAluno(string ra)
    {
        try
        {
            Connection.Open();
            string query = "select aluno.ra, aluno.nome, aluno.cpf, fone.telefone, fone.tipo from Aluno aluno left join fone_aluno fone on aluno.ra = fone.ra_aluno where aluno.ra = @ra";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                command.Parameters.Add(new SqlParameter("@ra", SqlDbType.NVarChar, 10)).Value = ra;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    List<Aluno> alunos = new List<Aluno>();
                    while (reader.Read())
                    {
                        Aluno? aluno = alunos.FirstOrDefault(a => a.RA == reader.GetString(0));
                        if (aluno == null)
                        {
                            aluno = new Aluno
                            {
                                RA = reader.GetString(0),
                                Nome = reader.GetString(1),
                                CPF = reader.GetString(2),
                                Telefones = new List<Telefone>()
                            };
                            alunos.Add(aluno);
                        }
                        if (!reader.IsDBNull(3))
                        {
                            aluno.Telefones.Add(new Telefone
                            {
                                Numero = reader.GetString(3),
                                Tipo = reader.GetString(4)
                            });
                        }
                    }
                    if (alunos.Count > 0)
                    {
                        ExibirAlunos(alunos);
                        return true;
                    }
                    else
                    {
                        Console.WriteLine("\nAluno não encontrado.");
                        return false;
                    }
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

    public void EditarAluno(AlunoRepository repositorio)
    {
        Aluno aluno = new Aluno();

        aluno.RA = Utils.LerCampo("RA (Aluno a editar): ");
        aluno.Nome = Utils.LerCampo("Nome: ");
        aluno.CPF = Utils.LerCampo("CPF: ");

        string telefoneAntigo = Utils.LerCampo("Telefone antigo: ");

        aluno.Telefones = new List<Telefone>
        {
            new Telefone
            {
                Numero = Utils.LerCampo("Novo telefone: "),
                Tipo = Utils.LerCampo("Tipo: ")
            }
        };

        Console.WriteLine(AtualizarAluno(aluno, telefoneAntigo)
            ? "Aluno atualizado com sucesso."
            : "Não foi possível atualizar o aluno.");
    }

    public bool AtualizarAluno(Aluno aluno, string telefoneAntigo)
    {
        using (SqlCommand command = new SqlCommand())
        {
            try
            {
                Connection.Open();
                command.Connection = Connection;
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "sp_atualizar_aluno";
                command.Parameters.Add(new SqlParameter("@ra", SqlDbType.NVarChar, 10)).Value = aluno.RA;
                command.Parameters.Add(new SqlParameter("@nome", SqlDbType.VarChar, 50)).Value = aluno.Nome;
                command.Parameters.Add(new SqlParameter("@cpf", SqlDbType.NVarChar, 11)).Value = aluno.CPF;
                command.Parameters.Add(new SqlParameter("@telefone_antigo", SqlDbType.NVarChar, 11)).Value = telefoneAntigo;
                command.Parameters.Add(new SqlParameter("@telefone_novo", SqlDbType.NVarChar, 11)).Value = aluno.Telefones[0].Numero;
                command.Parameters.Add(new SqlParameter("@tipo", SqlDbType.VarChar, 20)).Value = aluno.Telefones[0].Tipo;

                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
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
    }

    public void ExcluirAluno()
    {
        using (SqlCommand command = new SqlCommand())
        {
            try
            {
                Connection.Open();

                command.Connection = Connection;
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "sp_excluir_aluno";

                string ra = Utils.LerCampo("RA (Aluno a excluir): ");

                command.Parameters.Add(new SqlParameter("@ra", SqlDbType.NVarChar, 10)).Value = ra;

                command.ExecuteNonQuery();

                Console.WriteLine("Aluno excluído com sucesso.");
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Não foi possível excluir o aluno: " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }
        }
    }

    public List<Telefone> LerTelefones()
    {
        List<Telefone> telefones = new List<Telefone>();
        string numero;

        Console.WriteLine("\nDigite os telefones (Enter vazio para terminar).");

        do
        {
            Console.Write("Telefone: ");
            numero = (Console.ReadLine() ?? "").Trim();

            if (numero != "")
            {
                Telefone telefone = new Telefone();
                telefone.Numero = numero;
                telefone.Tipo = Utils.LerCampo("Tipo: ");
                telefones.Add(telefone);
            }
        }
        while (numero != "");

        return telefones;
    }

    public void ExibirAlunos(List<Aluno> alunos)
    {
        string cabecalho = Utils.Coluna("RA", 12) + Utils.Coluna("NOME", 30) + Utils.Coluna("CPF", 13) + Utils.Coluna("TELEFONES", 45);
        Console.WriteLine(cabecalho);
        Console.WriteLine(new string('-', cabecalho.Length));

        foreach (Aluno aluno in alunos)
        {
            string telefones = aluno.Telefones.Count == 0
                ? "-"
                : string.Join(", ", aluno.Telefones.Select(t => $"{t.Numero} ({t.Tipo})"));

            Console.WriteLine(Utils.Coluna(aluno.RA, 12) + Utils.Coluna(aluno.Nome, 30) +
                              Utils.Coluna(aluno.CPF, 13) + Utils.Coluna(telefones, 45));
        }
    }

}
