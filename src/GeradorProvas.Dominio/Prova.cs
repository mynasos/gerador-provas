namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

public class Prova
{
    private readonly List<Questao> _questoes;
    public int Id { get; }
    public string Nome { get; }
    public string Disciplina { get; }
    public IReadOnlyList<Questao> Questoes => _questoes.AsReadOnly();

    public Prova(int id, string nome, string disciplina, IEnumerable<Questao> questoes)
    {
        if (id <= 0)
        {
            throw new ArgumentException("O identificador deve ser maior que zero.");
        }
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Informe o nome da prova.");
        }
        if (string.IsNullOrWhiteSpace(disciplina))
        {
            throw new ArgumentException("Informe a disciplina.");
        }
        if (questoes == null)
        {
            throw new ArgumentException("Informe as questões da prova.");
        }
        _questoes = questoes.ToList();
        if (_questoes.Count == 0 || _questoes.Any(q => q == null))
        {
            throw new ArgumentException("A prova deve conter pelo menos uma questão válida.");
        }
        if (_questoes.Select(q => q.Id).Distinct().Count() != _questoes.Count)
        {
            throw new ArgumentException("Uma prova não pode ter questões repetidas.");
        }
        if (_questoes.Any(q => !string.Equals(q.Disciplina, disciplina.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException("Todas as questões devem pertencer à disciplina da prova.");
        }
        Id = id;
        Nome = nome.Trim();
        Disciplina = disciplina.Trim();
    }
}
