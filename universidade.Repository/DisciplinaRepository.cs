using Microsoft.Data.SqlClient;
using System.Data;
using universidade.Models;
using Universidade.Data;
using Universidade.Models;

namespace universidade.Repository;

public class DisciplinaRepository
{
    Utils Utils = new Utils();
    public SqlConnection Connection { get; }

    public DisciplinaRepository()
    {
        Connection = ConnectionDB.CreateConnection();
    }

    public void CadastrarDisciplina(DisciplinaRepository repositorio)
    {
        Disciplina disciplina = new Disciplina();

        disciplina.sigla = Utils.LerCampo("Sigla: ");
        disciplina.nome = Utils.LerCampo("Nome: ");
        Console.Write("Ementa (opcional): ");
        disciplina.ementa = (Console.ReadLine() ?? "").Trim();
        disciplina.carga_horaria = int.Parse(Utils.LerCampo("Carga horária: "));

        Console.WriteLine(repositorio.InserirDisciplina(disciplina)
            ? "Disciplina cadastrada com sucesso."
            : "Não foi possível cadastrar a disciplina.");
    }

    public bool InserirDisciplina(Disciplina disciplina)
    {
        if (disciplina.carga_horaria <= 0)
        {
            Console.WriteLine("A carga horária precisa ser maior que zero.");
            return false;
        }

        try
        {
            Connection.Open();
            string query = "insert into disciplina (sigla, nome, ementa, carga_horaria) values (@sigla, @nome, @ementa, @carga_horaria)";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                command.Parameters.Add(new SqlParameter("@sigla", SqlDbType.Char, 3)).Value = disciplina.sigla;
                command.Parameters.Add(new SqlParameter("@nome", SqlDbType.VarChar, 50)).Value = disciplina.nome;
                command.Parameters.Add(new SqlParameter("@ementa", SqlDbType.VarChar, 500)).Value = string.IsNullOrEmpty(disciplina.ementa) ? DBNull.Value : disciplina.ementa;
                command.Parameters.Add(new SqlParameter("@carga_horaria", SqlDbType.Int)).Value = disciplina.carga_horaria;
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

    public bool BuscarTodasDisciplinas()
    {
        List<Disciplina> disciplinas = new List<Disciplina>();
        try
        {
            Connection.Open();
            string query = "select sigla, nome, ementa, carga_horaria from disciplina";
            using (SqlCommand command = new SqlCommand(query, Connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    disciplinas.Add(new Disciplina
                    {
                        sigla = reader.GetString(0).Trim(),
                        nome = reader.GetString(1),
                        ementa = reader.IsDBNull(2) ? "" : reader.GetString(2),
                        carga_horaria = reader.GetInt32(3)
                    });
                }
            }

            if (disciplinas.Count > 0)
            {
                ExibirDisciplinas(disciplinas);

            }
            else
            {
                Console.WriteLine("\nNenhuma disciplina encontrada.");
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

    public bool PesquisarDisciplina(string sigla)
    {
        try
        {
            Connection.Open();
            string query = "select sigla, nome, ementa, carga_horaria from disciplina where sigla = @sigla";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                command.Parameters.Add(new SqlParameter("@sigla", SqlDbType.Char, 3)).Value = sigla;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Disciplina disciplina = new Disciplina
                        {
                            sigla = reader.GetString(0).Trim(),
                            nome = reader.GetString(1),
                            ementa = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            carga_horaria = reader.GetInt32(3)
                        };
                        ExibirDisciplinas(new List<Disciplina> { disciplina });
                        return true;
                    }
                    Console.WriteLine("\nDisciplina não encontrada.");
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

    public void EditarDisciplina(DisciplinaRepository repositorio)
    {
        Disciplina disciplina = new Disciplina();

        disciplina.sigla = Utils.LerCampo("Sigla (Disciplina a editar): ");
        disciplina.nome = Utils.LerCampo("Nome: ");
        Console.Write("Ementa (opcional): ");
        disciplina.ementa = (Console.ReadLine() ?? "").Trim();
        disciplina.carga_horaria = int.Parse(Utils.LerCampo("Carga horária: "));

        Console.WriteLine(repositorio.AtualizarDisciplina(disciplina)
            ? "Disciplina atualizada com sucesso."
            : "Não foi possível atualizar a disciplina.");
    }

    public bool AtualizarDisciplina(Disciplina disciplina)
    {
        if (disciplina.carga_horaria <= 0)
        {
            Console.WriteLine("A carga horária precisa ser maior que zero.");
            return false;
        }

        try
        {
            Connection.Open();
            string query = "update disciplina set nome = @nome, ementa = @ementa, carga_horaria = @carga_horaria where sigla = @sigla";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                command.Parameters.Add(new SqlParameter("@sigla", SqlDbType.Char, 3)).Value = disciplina.sigla;
                command.Parameters.Add(new SqlParameter("@nome", SqlDbType.VarChar, 50)).Value = disciplina.nome;
                command.Parameters.Add(new SqlParameter("@ementa", SqlDbType.VarChar, 500)).Value = string.IsNullOrEmpty(disciplina.ementa) ? DBNull.Value : disciplina.ementa;
                command.Parameters.Add(new SqlParameter("@carga_horaria", SqlDbType.Int)).Value = disciplina.carga_horaria;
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

    public void ExcluirDisciplina()
    {
        try
        {
            Connection.Open();
            string query = "delete from disciplina where sigla = @sigla";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                string sigla = Utils.LerCampo("Sigla (Disciplina a excluir): ");
                command.Parameters.Add(new SqlParameter("@sigla", SqlDbType.Char, 3)).Value = sigla;
                Console.WriteLine(command.ExecuteNonQuery() > 0
                    ? "Disciplina excluída com sucesso."
                    : "Disciplina não encontrada.");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine("Não foi possível excluir a disciplina: " + ex.Message);
        }
        finally
        {
            Connection.Close();
        }
    }

    public void ExibirDisciplinas(List<Disciplina> disciplinas)
    {
        string cabecalho = Utils.Coluna("SIGLA", 8) + Utils.Coluna("NOME", 30) + Utils.Coluna("EMENTA", 30) + Utils.Coluna("CARGA", 6);
        Console.WriteLine(cabecalho);
        Console.WriteLine(new string('-', cabecalho.Length));

        foreach (Disciplina disciplina in disciplinas)
        {
            string ementa = string.IsNullOrWhiteSpace(disciplina.ementa) ? "-" : disciplina.ementa;
            Console.WriteLine(Utils.Coluna(disciplina.sigla, 8) + Utils.Coluna(disciplina.nome, 30) +
                              Utils.Coluna(ementa, 30) + Utils.Coluna(disciplina.carga_horaria.ToString(), 6));
        }
    }
}
