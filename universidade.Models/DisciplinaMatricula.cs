namespace universidade.Models;

public class DisciplinaMatricula
{
    public int id { get; set; }
    public string sigla_disciplina { get; set; }
    public int codigo_matricula { get; set; }
    public int faltas { get; set; }
    public double? nota1 { get; set; }
    public double? nota2 { get; set; }
    public double? sub { get; set; }
    public double? media_final { get; set; }
    public string situacao { get; set; }
    public string nome_aluno { get; set; } = "";
    public string nome_disciplina { get; set; } = "";
}
