namespace universidade.Models;
    public class Utils
    {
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

    public string Coluna(string texto, int largura)
    {
        if (texto.Length > largura - 1)
        {
            texto = texto.Substring(0, largura - 4) + "...";
        }
        return texto.PadRight(largura);
    }
}
