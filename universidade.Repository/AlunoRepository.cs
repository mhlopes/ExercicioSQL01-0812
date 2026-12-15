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
}
