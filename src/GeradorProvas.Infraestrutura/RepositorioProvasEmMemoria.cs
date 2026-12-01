using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura;

public class RepositorioProvasEmMemoria : IRepositorioProvas
{
    private readonly List<Prova> _provas = new();
    private int _ultimoId;

    public int ObterProximoId()
    {
        return _ultimoId + 1;
    }

    public void Adicionar(Prova prova)
    {
        _provas.Add(prova);
        _ultimoId = prova.Id;
    }

    public Prova? ObterPorId(int id)
    {
        return _provas.FirstOrDefault(p => p.Id == id);
    }
}
