using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

public class ServicoCadastroQuestao
{
    private readonly IRepositorioQuestoes _repositorio;

    public ServicoCadastroQuestao(IRepositorioQuestoes repositorio)
    {
        _repositorio = repositorio;
    }

    public int Cadastrar(CadastroQuestaoDto dados)
    {
        if (dados == null || dados.Alternativas == null)
        {
            throw new ArgumentException("Informe os dados da questão e suas alternativas.");
        }

        var alternativas = new List<Alternativa>();
        foreach (var alternativa in dados.Alternativas)
        {
            if (alternativa == null)
            {
                throw new ArgumentException("A alternativa não pode ser nula.");
            }
            alternativas.Add(new Alternativa(alternativa.Texto, alternativa.Correta));
        }

        int id = _repositorio.ObterProximoId();
        var questao = new Questao(id, dados.Disciplina, dados.Conteudo, dados.Enunciado, alternativas);
        _repositorio.Adicionar(questao);
        return questao.Id;
    }
}
