using Microsoft.Data.SqlClient;
using System.Data;
using Universidade.Data;
using Universidade.Models;

namespace Universidade.Repository;

public class AlunoRepository
{
    public SqlConnection Connection { get; }

    public AlunoRepository()
    {
        Connection = ConnectionDB.CreateConnection();
    }

    public void CadastrarAluno(AlunoRepository repositorio)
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

                    command.Parameters.Add(new SqlParameter("@ra", SqlDbType.VarChar)).Value = aluno.RA;
                    command.Parameters.Add(new SqlParameter("@nome", SqlDbType.VarChar)).Value = aluno.Nome;
                    command.Parameters.Add(new SqlParameter("@cpf", SqlDbType.VarChar)).Value = aluno.CPF;

                    command.ExecuteNonQuery();

                    command.CommandText = "SP_InserirFoneAluno";

                    foreach (Telefone telefone in aluno.Telefones)
                    {
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@pRA_Aluno", SqlDbType.VarChar)).Value = aluno.RA;
                        command.Parameters.Add(new SqlParameter("@pFone", SqlDbType.VarChar)).Value = telefone.Numero;
                        command.Parameters.Add(new SqlParameter("@tipo", SqlDbType.VarChar)).Value = telefone.Tipo;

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
                        Aluno aluno = new Aluno
                        {
                            RA = long.Parse(reader.GetString(0)),
                            Nome = reader.GetString(1),
                            CPF = reader.GetString(2),
                            Telefones = new List<Telefone>
                            {
                                new Telefone()
                                {
                                    Numero = reader.IsDBNull(3) ?  0 : long.Parse(reader.GetString(3)),
                                    Tipo = reader.IsDBNull(4) ? "N/A" : reader.GetString(4)
                                }

                            }
                        };
                        alunos.Add(aluno);
                    }
                }
            }
            if (alunos.Count > 0)
            {
                Console.WriteLine("\nAlunos encontrados:");
                foreach (Aluno aluno in alunos)
                {
                    Console.WriteLine($"RA: {aluno.RA}, Nome: {aluno.Nome}, CPF: {aluno.CPF}, " +
                                        $"Telefone: {string.Join(", ", aluno.Telefones.Select(t => $"{t.Numero} ({t.Tipo})"))}");
                }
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

    public bool PesquisarAluno(long ra)
    {
        try
        {
            Connection.Open();
            string query = "select aluno.ra, aluno.nome, aluno.cpf, fone.telefone, fone.tipo from Aluno aluno left join fone_aluno fone on aluno.ra = fone.ra_aluno where aluno.ra = @ra";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                command.Parameters.Add(new SqlParameter("@ra", SqlDbType.VarChar)).Value = ra.ToString();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Aluno aluno = new Aluno
                        {
                            RA = long.Parse(reader.GetString(0)),
                            Nome = reader.GetString(1),
                            CPF = reader.GetString(2),
                            Telefones = new List<Telefone>
                            {
                                new Telefone()
                                {
                                    Numero = reader.IsDBNull(3) ?  0 : long.Parse(reader.GetString(3)),
                                    Tipo = reader.IsDBNull(4) ? "N/A" : reader.GetString(4)
                                }
                            }
                        };
                        Console.WriteLine($"\nRA: {aluno.RA}, Nome: {aluno.Nome}, CPF: {aluno.CPF}, " +
                                          $"Telefone: {string.Join(", ", aluno.Telefones.Select(t => $"{t.Numero} ({t.Tipo})"))}");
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

        aluno.RA = long.Parse(LerCampo("RA (Aluno a editar): "));
        aluno.Nome = LerCampo("Nome: ");
        aluno.CPF = LerCampo("CPF: ");

        long telefoneAntigo = long.Parse(LerCampo("Telefone antigo: "));

        aluno.Telefones = new List<Telefone>
        {
            new Telefone
            {
                Numero = long.Parse(LerCampo("Novo telefone: ")),
                Tipo = LerCampo("Tipo: ")
            }
        };

        Console.WriteLine(AtualizarAluno(aluno, telefoneAntigo)
            ? "Aluno atualizado com sucesso."
            : "Não foi possível atualizar o aluno.");
    }

    public bool AtualizarAluno(Aluno aluno, long telefoneAntigo)
    {
        using (SqlCommand command = new SqlCommand())
        {
            try
            {
                Connection.Open();
                command.Connection = Connection;
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "sp_atualizar_aluno";
                command.Parameters.Add(new SqlParameter("@ra", SqlDbType.VarChar)).Value = aluno.RA;
                command.Parameters.Add(new SqlParameter("@nome", SqlDbType.VarChar)).Value = aluno.Nome;
                command.Parameters.Add(new SqlParameter("@cpf", SqlDbType.VarChar)).Value = aluno.CPF;
                command.Parameters.Add(new SqlParameter("@telefone_antigo", SqlDbType.VarChar)).Value = telefoneAntigo;
                command.Parameters.Add(new SqlParameter("@telefone_novo", SqlDbType.VarChar)).Value = aluno.Telefones[0].Numero;
                command.Parameters.Add(new SqlParameter("@tipo", SqlDbType.VarChar)).Value = aluno.Telefones[0].Tipo;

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

                long ra = long.Parse(LerCampo("RA (Aluno a excluir): "));

                command.Parameters.Add(new SqlParameter("@ra", SqlDbType.NVarChar)).Value = ra.ToString();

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

    public string LerCampo(string mensagem)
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
                telefone.Numero = long.Parse(numero);
                telefone.Tipo = LerCampo("Tipo: ");
                telefones.Add(telefone);
            }
        }
        while (numero != "");

        return telefones;
    }
}