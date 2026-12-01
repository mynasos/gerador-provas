using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

public class ServicoConsultaQuestao
{
    private readonly IRepositorioQuestoes _repositorio;

    public ServicoConsultaQuestao(IRepositorioQuestoes repositorio)
    {
        _repositorio = repositorio;
    }

    public QuestaoDto ObterPorId(int id)
    {
        var questao = _repositorio.ObterPorId(id);
        if (questao == null)
        {
            throw new RecursoNaoEncontradoException($"Questão {id} não encontrada.");
        }

        return ParaDto(questao);
    }

    public List<QuestaoDto> Listar(string disciplina, string? conteudo)
    {
        if (string.IsNullOrWhiteSpace(disciplina))
        {
            throw new ArgumentException("Informe a disciplina.");
        }

        var questoes = _repositorio.Listar(disciplina.Trim(), conteudo?.Trim());
        var resultado = new List<QuestaoDto>();
        foreach (var questao in questoes)
        {
            resultado.Add(ParaDto(questao));
        }

        return resultado;
    }

    private static QuestaoDto ParaDto(Questao questao)
    {
        var alternativas = new List<AlternativaDto>();
        char letra = 'A';
        char letraCorreta = 'A';

        foreach (var alternativa in questao.Alternativas)
        {
            alternativas.Add(new AlternativaDto(letra, alternativa.Texto));
            if (alternativa.Correta)
            {
                letraCorreta = letra;
            }
            letra++;
        }

        return new QuestaoDto(questao.Id, questao.Disciplina, questao.Conteudo,
            questao.Enunciado, alternativas, letraCorreta);
    }
}
