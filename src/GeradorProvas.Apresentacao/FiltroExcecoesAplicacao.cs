using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Apresentacao;

public class FiltroExcecoesAplicacao : IExceptionFilter
{
    public void OnException(ExceptionContext contexto)
    {
        int status;
        string titulo;

        if (contexto.Exception is ArgumentException)
        {
            status = StatusCodes.Status400BadRequest;
            titulo = "Dados inválidos";
        }
        else if (contexto.Exception is RecursoNaoEncontradoException)
        {
            status = StatusCodes.Status404NotFound;
            titulo = "Recurso não encontrado";
        }
        else if (contexto.Exception is RegraNegocioException)
        {
            status = StatusCodes.Status422UnprocessableEntity;
            titulo = "Regra de negócio";
        }
        else
        {
            return;
        }

        var erro = new ProblemDetails
        {
            Status = status,
            Title = titulo,
            Detail = contexto.Exception.Message
        };

        contexto.Result = new ObjectResult(erro) { StatusCode = status };
        contexto.ExceptionHandled = true;
    }
}
