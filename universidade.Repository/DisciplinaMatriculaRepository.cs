using Microsoft.Data.SqlClient;
using System.Data;
using Universidade.Data;
using universidade.Models;
using Universidade.Models;

namespace universidade.Repository;

public class DisciplinaMatriculaRepository
{
    Utils Utils = new Utils();
    public SqlConnection Connection { get; }

    public DisciplinaMatriculaRepository()
    {
        Connection = ConnectionDB.CreateConnection();
    }

    public void CadastrarVinculo()
    {
        DisciplinaMatricula vinculo = new DisciplinaMatricula();

        ExibirOpcoesVinculo();
        vinculo.codigo_matricula = int.Parse(Utils.LerCampo("Código da matrícula: "));
        vinculo.sigla_disciplina = Utils.LerCampo("Sigla da disciplina: ").Trim().ToUpper();

        Console.WriteLine(InserirVinculo(vinculo)
            ? "Disciplina vinculada à matrícula com sucesso."
            : "Não foi possível vincular a disciplina.");
    }

    public bool InserirVinculo(DisciplinaMatricula vinculo)
    {
        try
        {
            Connection.Open();

            using (SqlCommand command = new SqlCommand("select count(*) from matricula where codigo = @codigo", Connection))
            {
                command.Parameters.Add(new SqlParameter("@codigo", SqlDbType.Int)).Value = vinculo.codigo_matricula;
                if ((int)command.ExecuteScalar() == 0)
                {
                    Console.WriteLine("O código informado não corresponde a uma matrícula cadastrada.");
                    return false;
                }
            }

            using (SqlCommand command = new SqlCommand("select count(*) from disciplina where sigla = @sigla", Connection))
            {
                command.Parameters.Add(new SqlParameter("@sigla", SqlDbType.Char, 3)).Value = vinculo.sigla_disciplina;
                if ((int)command.ExecuteScalar() == 0)
                {
                    Console.WriteLine("A sigla informada não corresponde a uma disciplina cadastrada.");
                    return false;
                }
            }

            string query = "insert into disciplina_matricula (codigo_matricula, sigla_disciplina) values (@codigo_matricula, @sigla_disciplina)";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                command.Parameters.Add(new SqlParameter("@codigo_matricula", SqlDbType.Int)).Value = vinculo.codigo_matricula;
                command.Parameters.Add(new SqlParameter("@sigla_disciplina", SqlDbType.Char, 3)).Value = vinculo.sigla_disciplina;
                return command.ExecuteNonQuery() > 0;
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Erro SQL {ex.Number}: {ex.Message}");
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }

    private void ExibirOpcoesVinculo()
    {
        try
        {
            Connection.Open();
            List<string> matriculas = new List<string>();
            Console.WriteLine("\nMatrículas disponíveis (código e aluno):");
            using (SqlCommand command = new SqlCommand("select m.codigo, a.nome from matricula m inner join aluno a on m.ra_aluno = a.ra order by m.codigo", Connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    matriculas.Add($"Código: {reader.GetInt32(0)} | Aluno: {reader.GetString(1)}");
                }
            }
            if (matriculas.Count > 0)
            {
                foreach (string matricula in matriculas)
                {
                    Console.WriteLine(matricula);
                }
            }
            else
            {
                Console.WriteLine("Nenhuma matrícula cadastrada.");
            }

            List<Disciplina> disciplinas = new List<Disciplina>();
            Console.WriteLine("\nDisciplinas disponíveis (sigla e nome):");
            using (SqlCommand command = new SqlCommand("select sigla, nome, ementa, carga_horaria from disciplina order by sigla", Connection))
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
                foreach (Disciplina disciplina in disciplinas)
                {
                    Console.WriteLine($"{disciplina.sigla} | {disciplina.nome}");
                }
            }
            else
            {
                Console.WriteLine("Nenhuma disciplina cadastrada.");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Não foi possível carregar as opções: {ex.Message}");
        }
        finally
        {
            Connection.Close();
        }
    }

    public bool BuscarTodosVinculos()
    {
        List<DisciplinaMatricula> vinculos = new List<DisciplinaMatricula>();
        try
        {
            Connection.Open();
            string query = "select dm.id, dm.codigo_matricula, a.nome, d.sigla, d.nome, dm.faltas, " +
                           "dm.nota1, dm.nota2, dm.sub, dm.media_final, dm.situacao " +
                           "from disciplina_matricula dm " +
                           "inner join matricula m on dm.codigo_matricula = m.codigo " +
                           "inner join aluno a on m.ra_aluno = a.ra " +
                           "inner join disciplina d on dm.sigla_disciplina = d.sigla " +
                           "order by dm.codigo_matricula, dm.sigla_disciplina";

            using (SqlCommand command = new SqlCommand(query, Connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    vinculos.Add(new DisciplinaMatricula
                    {
                        id = reader.GetInt32(0),
                        codigo_matricula = reader.GetInt32(1),
                        nome_aluno = reader.GetString(2),
                        sigla_disciplina = reader.GetString(3).Trim(),
                        nome_disciplina = reader.GetString(4),
                        faltas = reader.GetInt32(5),
                        nota1 = reader.IsDBNull(6) ? null : reader.GetDouble(6),
                        nota2 = reader.IsDBNull(7) ? null : reader.GetDouble(7),
                        sub = reader.IsDBNull(8) ? null : reader.GetDouble(8),
                        media_final = reader.IsDBNull(9) ? null : reader.GetDouble(9),
                        situacao = reader.GetString(10)
                    });
                }
            }

            if (vinculos.Count > 0)
            {
                ExibirVinculos(vinculos);
            }
            else
            {
                Console.WriteLine("Nenhum vínculo encontrado.");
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

    public bool PesquisarVinculosMatricula(int codigoMatricula)
    {
        List<DisciplinaMatricula> vinculos = new List<DisciplinaMatricula>();
        try
        {
            Connection.Open();
            string query = "select dm.id, dm.codigo_matricula, a.nome, d.sigla, d.nome, dm.faltas, " +
                           "dm.nota1, dm.nota2, dm.sub, dm.media_final, dm.situacao " +
                           "from disciplina_matricula dm " +
                           "inner join matricula m on dm.codigo_matricula = m.codigo " +
                           "inner join aluno a on m.ra_aluno = a.ra " +
                           "inner join disciplina d on dm.sigla_disciplina = d.sigla " +
                           "where dm.codigo_matricula = @codigo_matricula " +
                           "order by dm.sigla_disciplina";

            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                command.Parameters.Add(new SqlParameter("@codigo_matricula", SqlDbType.Int)).Value = codigoMatricula;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        vinculos.Add(new DisciplinaMatricula
                        {
                            id = reader.GetInt32(0),
                            codigo_matricula = reader.GetInt32(1),
                            nome_aluno = reader.GetString(2),
                            sigla_disciplina = reader.GetString(3).Trim(),
                            nome_disciplina = reader.GetString(4),
                            faltas = reader.GetInt32(5),
                            nota1 = reader.IsDBNull(6) ? null : reader.GetDouble(6),
                            nota2 = reader.IsDBNull(7) ? null : reader.GetDouble(7),
                            sub = reader.IsDBNull(8) ? null : reader.GetDouble(8),
                            media_final = reader.IsDBNull(9) ? null : reader.GetDouble(9),
                            situacao = reader.GetString(10)
                        });
                    }
                }
            }

            if (vinculos.Count > 0)
            {
                ExibirVinculos(vinculos);
            }
            else
            {
                Console.WriteLine("Nenhuma disciplina encontrada para essa matrícula.");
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

    public void AtualizarFaltas()
    {
        int id = int.Parse(Utils.LerCampo("ID da matrícula-disciplina: "));
        int faltas = int.Parse(Utils.LerCampo("Total de faltas: "));
        if (faltas < 0)
        {
            Console.WriteLine("O número de faltas não pode ser negativo.");
            return;
        }

        try
        {
            Connection.Open();
            string query = "update disciplina_matricula set faltas = @faltas " +
                           "where id = @id";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                command.Parameters.Add(new SqlParameter("@faltas", SqlDbType.Int)).Value = faltas;
                command.Parameters.Add(new SqlParameter("@id", SqlDbType.Int)).Value = id;

                Console.WriteLine(command.ExecuteNonQuery() > 0
                    ? "Faltas atualizadas. A situação da disciplina foi recalculada."
                    : "Vínculo matrícula-disciplina não encontrado.");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            Console.ReadKey();
            Console.Clear();
        }
        finally
        {
            Connection.Close();
        }
    }

    public void InserirNota()
    {
        int numeroNota = int.Parse(Utils.LerCampo("Qual nota deseja lançar (1 ou 2)? "));
        if (numeroNota != 1 && numeroNota != 2)
        {
            Console.WriteLine("Informe 1 ou 2.");
            return;
        }

        int codigoMatricula = int.Parse(Utils.LerCampo("Código da matrícula: "));
        string siglaDisciplina = Utils.LerCampo("Sigla da disciplina: ").ToUpper();
        double nota = double.Parse(Utils.LerCampo($"Nota {numeroNota}: "));
        string colunaNota = numeroNota == 1 ? "nota1" : "nota2";

        try
        {
            Connection.Open();
            using (SqlTransaction transacao = Connection.BeginTransaction())
            {
                string queryAtualizar = $"update disciplina_matricula set {colunaNota} = @nota " +
                                        "where codigo_matricula = @codigo_matricula and sigla_disciplina = @sigla_disciplina";
                int linhasAfetadas;
                using (SqlCommand command = new SqlCommand(queryAtualizar, Connection, transacao))
                {
                    command.Parameters.Add(new SqlParameter("@nota", SqlDbType.Float)).Value = nota;
                    command.Parameters.Add(new SqlParameter("@codigo_matricula", SqlDbType.Int)).Value = codigoMatricula;
                    command.Parameters.Add(new SqlParameter("@sigla_disciplina", SqlDbType.Char, 3)).Value = siglaDisciplina;
                    linhasAfetadas = command.ExecuteNonQuery();
                }

                if (linhasAfetadas == 0)
                {
                    string queryInserir = $"insert into disciplina_matricula (codigo_matricula, sigla_disciplina, {colunaNota}) " +
                                          "values (@codigo_matricula, @sigla_disciplina, @nota)";
                    using (SqlCommand command = new SqlCommand(queryInserir, Connection, transacao))
                    {
                        command.Parameters.Add(new SqlParameter("@codigo_matricula", SqlDbType.Int)).Value = codigoMatricula;
                        command.Parameters.Add(new SqlParameter("@sigla_disciplina", SqlDbType.Char, 3)).Value = siglaDisciplina;
                        command.Parameters.Add(new SqlParameter("@nota", SqlDbType.Float)).Value = nota;
                        command.ExecuteNonQuery();
                    }
                }

                transacao.Commit();
                Console.WriteLine(linhasAfetadas > 0
                    ? $"Nota {numeroNota} atualizada. A situação da disciplina foi recalculada."
                    : $"Vínculo criado com a nota {numeroNota}. A situação da disciplina foi calculada.");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Connection.Close();
        }
    }

    public int QuantidadeVinculosParaSubstitutiva()
    {
        try
        {
            Connection.Open();
            string query = "select count(*) from disciplina_matricula " +
                           "where nota1 is not null and nota2 is not null " +
                           "and (nota1 + nota2) / 2.0 < 6 and sub is null " +
                           "and situacao = 'Aguardando substitutiva'";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                return (int)command.ExecuteScalar();
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            return 0;
        }
        finally
        {
            Connection.Close();
        }
    }

    public void InserirSubstitutiva()
    {
        ExibirVinculosParaSubstitutiva();

        int id = int.Parse(Utils.LerCampo("ID do vínculo para lançar a substitutiva: "));
        double nota = double.Parse(Utils.LerCampo("Nota substitutiva: "));

        try
        {
            Connection.Open();
            string query = "update disciplina_matricula set sub = @sub " +
                           "where id = @id and nota1 is not null and nota2 is not null " +
                           "and (nota1 + nota2) / 2.0 < 6 and sub is null " +
                           "and situacao = 'Aguardando substitutiva'";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                command.Parameters.Add(new SqlParameter("@sub", SqlDbType.Float)).Value = nota;
                command.Parameters.Add(new SqlParameter("@id", SqlDbType.Int)).Value = id;

                Console.WriteLine(command.ExecuteNonQuery() > 0
                    ? "Nota substitutiva registrada. A média final e a situação foram recalculadas."
                    : "Esse vínculo não está mais pendente de substitutiva.");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Connection.Close();
        }
    }

    private void ExibirVinculosParaSubstitutiva()
    {
        List<DisciplinaMatricula> vinculos = new List<DisciplinaMatricula>();
        try
        {
            Connection.Open();
            string query = "select dm.id, dm.codigo_matricula, a.nome, d.sigla, d.nome, dm.faltas, " +
                           "dm.nota1, dm.nota2, dm.sub, dm.media_final, dm.situacao " +
                           "from disciplina_matricula dm " +
                           "inner join matricula m on dm.codigo_matricula = m.codigo " +
                           "inner join aluno a on m.ra_aluno = a.ra " +
                           "inner join disciplina d on dm.sigla_disciplina = d.sigla " +
                           "where dm.nota1 is not null and dm.nota2 is not null " +
                           "and (dm.nota1 + dm.nota2) / 2.0 < 6 and dm.sub is null " +
                           "and dm.situacao = 'Aguardando substitutiva' " +
                           "order by dm.codigo_matricula, d.sigla";

            using (SqlCommand command = new SqlCommand(query, Connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    vinculos.Add(new DisciplinaMatricula
                    {
                        id = reader.GetInt32(0),
                        codigo_matricula = reader.GetInt32(1),
                        nome_aluno = reader.GetString(2),
                        sigla_disciplina = reader.GetString(3).Trim(),
                        nome_disciplina = reader.GetString(4),
                        faltas = reader.GetInt32(5),
                        nota1 = reader.IsDBNull(6) ? null : reader.GetDouble(6),
                        nota2 = reader.IsDBNull(7) ? null : reader.GetDouble(7),
                        sub = reader.IsDBNull(8) ? null : reader.GetDouble(8),
                        media_final = reader.IsDBNull(9) ? null : reader.GetDouble(9),
                        situacao = reader.GetString(10)
                    });
                }
            }

            if (vinculos.Count > 0)
            {
                ExibirVinculos(vinculos);
            }
            else
            {
                Console.WriteLine("Nenhum vínculo está pendente de substitutiva.");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Connection.Close();
        }
    }

    public void ExibirVinculos(List<DisciplinaMatricula> vinculos)
    {
        string cabecalho = Utils.Coluna("ID", 5) + Utils.Coluna("CÓD. MAT.", 9) +
                           Utils.Coluna("ALUNO", 20) + Utils.Coluna("SIGLA", 7) +
                           Utils.Coluna("DISCIPLINA", 20) + Utils.Coluna("FALTAS", 7) +
                           Utils.Coluna("N1", 6) + Utils.Coluna("N2", 6) + Utils.Coluna("SUB", 6) +
                           Utils.Coluna("MÉDIA", 7) + Utils.Coluna("SITUAÇÃO", 22);
        Console.WriteLine(cabecalho);
        Console.WriteLine(new string('-', cabecalho.Length));

        foreach (DisciplinaMatricula vinculo in vinculos)
        {
            Console.WriteLine(Utils.Coluna(vinculo.id.ToString(), 5) + Utils.Coluna(vinculo.codigo_matricula.ToString(), 9) +
                              Utils.Coluna(vinculo.nome_aluno, 20) + Utils.Coluna(vinculo.sigla_disciplina.Trim(), 7) +
                              Utils.Coluna(vinculo.nome_disciplina, 20) + Utils.Coluna(vinculo.faltas.ToString(), 7) +
                              Utils.Coluna(ExibirNota(vinculo.nota1), 6) + Utils.Coluna(ExibirNota(vinculo.nota2), 6) +
                              Utils.Coluna(ExibirNota(vinculo.sub), 6) + Utils.Coluna(ExibirNota(vinculo.media_final), 7) +
                              Utils.Coluna(vinculo.situacao, 22));
        }
    }

    private string ExibirNota(double? nota)
    {
        return nota.HasValue ? nota.Value.ToString("0.##") : "-";
    }

}
