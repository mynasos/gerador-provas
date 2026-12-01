using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura;

public class RepositorioQuestoesEmMemoria : IRepositorioQuestoes
{
    private readonly List<Questao> _questoes = new();
    private int _ultimoId;

    public int ObterProximoId()
    {
        return _ultimoId + 1;
    }

    public void Adicionar(Questao questao)
    {
        _questoes.Add(questao);
        _ultimoId = questao.Id;
    }

    public Questao? ObterPorId(int id)
    {
        return _questoes.FirstOrDefault(q => q.Id == id);
    }

    public IReadOnlyList<Questao> Listar(string disciplina, string? conteudo)
    {
        var questoes = _questoes.Where(q =>
            string.Equals(q.Disciplina, disciplina, StringComparison.OrdinalIgnoreCase));

        if (conteudo != null)
        {
            questoes = questoes.Where(q =>
                string.Equals(q.Conteudo, conteudo, StringComparison.OrdinalIgnoreCase));
        }

        return questoes.ToList();
    }

    public IReadOnlyList<Questao> Filtrar(string disciplina, IReadOnlyList<string> conteudos)
    {
        return _questoes.Where(q =>
            string.Equals(q.Disciplina, disciplina, StringComparison.OrdinalIgnoreCase)
            && conteudos.Contains(q.Conteudo, StringComparer.OrdinalIgnoreCase)).ToList();
    }
}
