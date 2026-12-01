namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

public class Questao
{
    private readonly List<Alternativa> _alternativas;
    public int Id { get; }
    public string Disciplina { get; }
    public string Conteudo { get; }
    public string Enunciado { get; }
    public IReadOnlyList<Alternativa> Alternativas => _alternativas.AsReadOnly();

    public Questao(int id, string disciplina, string conteudo, string enunciado,
        IEnumerable<Alternativa> alternativas)
    {
        if (id <= 0)
        {
            throw new ArgumentException("O identificador deve ser maior que zero.");
        }
        if (string.IsNullOrWhiteSpace(disciplina))
        {
            throw new ArgumentException("Informe a disciplina.");
        }
        if (string.IsNullOrWhiteSpace(conteudo))
        {
            throw new ArgumentException("Informe o conteúdo da questão.");
        }
        if (string.IsNullOrWhiteSpace(enunciado))
        {
            throw new ArgumentException("Informe o enunciado da questão.");
        }
        if (alternativas == null)
        {
            throw new ArgumentException("Informe as alternativas da questão.");
        }
        _alternativas = alternativas.ToList();
        if (_alternativas.Count < 2 || _alternativas.Count > 5 || _alternativas.Any(a => a == null))
        {
            throw new ArgumentException("A questão deve ter de 2 a 5 alternativas válidas.");
        }
        if (_alternativas.Count(a => a.Correta) != 1)
        {
            throw new ArgumentException("Exatamente uma alternativa deve ser correta.");
        }
        Id = id;
        Disciplina = disciplina.Trim();
        Conteudo = conteudo.Trim();
        Enunciado = enunciado.Trim();
    }
}
