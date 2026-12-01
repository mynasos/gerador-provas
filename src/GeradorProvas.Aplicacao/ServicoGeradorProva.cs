using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

public class ServicoGeradorProva
{
    private readonly IRepositorioQuestoes _repositorioQuestoes;
    private readonly IRepositorioProvas _repositorioProvas;
    private readonly IEmbaralhador _embaralhador;

    public ServicoGeradorProva(IRepositorioQuestoes repositorioQuestoes,
        IRepositorioProvas repositorioProvas, IEmbaralhador embaralhador)
    {
        _repositorioQuestoes = repositorioQuestoes;
        _repositorioProvas = repositorioProvas;
        _embaralhador = embaralhador;
    }

    public ProvaDto GerarProva(GeracaoProvaDto dados)
    {
        if (dados == null)
        {
            throw new ArgumentException("Informe os dados para gerar a prova.");
        }
        if (string.IsNullOrWhiteSpace(dados.Nome) || string.IsNullOrWhiteSpace(dados.Disciplina))
        {
            throw new ArgumentException("Informe o nome e a disciplina da prova.");
        }
        if (dados.Conteudos == null)
        {
            throw new ArgumentException("Informe os conteúdos da prova.");
        }
        if (dados.Conteudos.Count == 0 || dados.Conteudos.Any(c => string.IsNullOrWhiteSpace(c)))
        {
            throw new ArgumentException("Informe pelo menos um conteúdo válido.");
        }
        if (dados.NumeroQuestoes <= 0)
        {
            throw new ArgumentException("O número de questões deve ser maior que zero.");
        }
        var questoes = _repositorioQuestoes.Filtrar(dados.Disciplina.Trim(),
            dados.Conteudos.Select(c => c.Trim()).ToList());
        if (questoes.Count < dados.NumeroQuestoes)
        {
            throw new RegraNegocioException($"Existem {questoes.Count} questões disponíveis para o filtro; foram solicitadas {dados.NumeroQuestoes}.");
        }
        var sorteadas = _embaralhador.Embaralhar(questoes).Take(dados.NumeroQuestoes).ToList();
        var prova = new Prova(_repositorioProvas.ObterProximoId(), dados.Nome, dados.Disciplina, sorteadas);
        _repositorioProvas.Adicionar(prova);
        return MapeadorProva.ParaDto(prova);
    }
}
