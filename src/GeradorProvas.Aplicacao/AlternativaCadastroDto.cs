using System.Text.Json.Serialization;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

public record AlternativaCadastroDto(string Texto, [property: JsonRequired] bool Correta);
