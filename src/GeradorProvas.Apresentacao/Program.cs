using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Apresentacao;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IRepositorioQuestoes, RepositorioQuestoesEmMemoria>();
builder.Services.AddSingleton<IRepositorioProvas, RepositorioProvasEmMemoria>();
builder.Services.AddSingleton(Random.Shared);
builder.Services.AddScoped<IEmbaralhador, EmbaralhadorAleatorio>();
builder.Services.AddScoped<ServicoCadastroQuestao>();
builder.Services.AddScoped<ServicoConsultaQuestao>();
builder.Services.AddScoped<ServicoGeradorProva>();
builder.Services.AddScoped<ServicoConsultaProva>();
builder.Services.AddControllers(opcoes => opcoes.Filters.Add<FiltroExcecoesAplicacao>());
var app = builder.Build();
app.MapControllers();
app.Run();
