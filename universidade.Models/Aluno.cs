namespace Universidade.Models;

public class Aluno
{
    public long RA { get; set; }
    public string Nome { get; set; }
    public string CPF { get; set; }
    public List<Telefone> Telefones { get; set; }


}
