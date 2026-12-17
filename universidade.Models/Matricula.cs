using System;
using System.Collections.Generic;
using System.Text;

namespace universidade.Models;

public class Matricula
{
    public int codigo { get; set; }
    public string RA_Aluno { get; set; } = "";
    public int ano { get; set; }
    public int semestre { get; set; }
    public string situacao { get; set; }

}
