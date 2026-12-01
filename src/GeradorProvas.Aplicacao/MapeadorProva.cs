using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

public static class MapeadorProva
{
    public static ProvaDto ParaDto(Prova prova)
    {
        var questoes = new List<QuestaoProvaDto>();
        int numero = 1;

        foreach (var questao in prova.Questoes)
        {
            var alternativas = new List<AlternativaDto>();
            char letra = 'A';

            foreach (var alternativa in questao.Alternativas)
            {
                alternativas.Add(new AlternativaDto(letra, alternativa.Texto));
                letra++;
            }

            questoes.Add(new QuestaoProvaDto(numero, questao.Enunciado, alternativas));
            numero++;
        }

        return new ProvaDto(prova.Id, prova.Nome, prova.Disciplina, questoes);
    }
}
