namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

public class Alternativa
{
    public string Texto { get; }
    public bool Correta { get; }

    public Alternativa(string texto, bool correta)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            throw new ArgumentException("Informe o texto da alternativa.");
        }
        Texto = texto.Trim();
        Correta = correta;
    }
}
