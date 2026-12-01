using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura;

public class EmbaralhadorAleatorio : IEmbaralhador
{
    private readonly Random _aleatorio;

    public EmbaralhadorAleatorio(Random aleatorio)
    {
        _aleatorio = aleatorio;
    }

    public List<Questao> Embaralhar(IReadOnlyList<Questao> questoes)
    {
        var copia = questoes.ToList();
        for (int i = copia.Count - 1; i > 0; i--)
        {
            int posicao = _aleatorio.Next(i + 1);
            Questao temporaria = copia[i];
            copia[i] = copia[posicao];
            copia[posicao] = temporaria;
        }

        return copia;
    }
}
