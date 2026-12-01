GERADOR DE PROVAS

API em C# e .NET 10 para cadastrar questões de múltipla escolha e gerar provas
por disciplina e conteúdo. Os dados ficam em memória até a aplicação ser encerrada.

EXECUTAR
É necessário ter o .NET SDK 10 instalado.
Abra um terminal na pasta do projeto e execute:

dotnet build GeradorProvas.slnx
dotnet run --project src/GeradorProvas.Apresentacao

A API atende em http://localhost:5080. Não há página na rota inicial.

TESTAR
Abra GeradorProvas.http no Visual Studio ou no VS Code com a extensão REST Client.
Execute as requisições em ordem: cadastrar questões, consultar, listar, gerar uma
prova e consultar a prova criada. No final há exemplos de erros 400, 404 e 422.
Reinicie a API para repetir os exemplos com os IDs começando em 1.

ESTRUTURA
Domínio: classes Questao, Alternativa e Prova, com suas regras.
Aplicação: serviços, interfaces dos repositórios, DTOs e mapeador.
Infraestrutura: repositórios em memória e sorteio das questões.
Apresentação: controllers, tratamento das respostas HTTP e configuração da injeção.

Para apresentar, use as anotações de ROTEIRO-APRESENTACAO.txt.
