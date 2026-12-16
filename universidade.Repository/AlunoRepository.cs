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
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }
    }

    public bool BuscarAlunos()
    {
        List<Aluno> alunos = new List<Aluno>();
        try
        {
            Connection.Open();
            string query = "select ra, nome, cpf from Aluno";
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
                            CPF = reader.GetString(2)
                        };
                        alunos.Add(aluno);
                    }
                }
            }
            if (alunos.Count > 0)
            {
                Console.WriteLine("Alunos encontrados:");
                foreach (Aluno aluno in alunos)
                {
                    Console.WriteLine($"RA: {aluno.RA}, Nome: {aluno.Nome}, CPF: {aluno.CPF}");
                }
            }
            else
            {
                Console.WriteLine("Nenhum aluno encontrado.");
            }
            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }
}
