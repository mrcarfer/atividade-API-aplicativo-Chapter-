# Chapter API — SENAI

API REST para gerenciamento de livros do aplicativo Chapter, desenvolvida em C# com ASP.NET Core e SQL Server Express.

## Funcionalidades

- `GET /api/livros` — lista os livros.
- `GET /api/livros/{id}` — consulta um livro por ID.
- `POST /api/livros` — cadastra um livro (JWT obrigatório).
- `PUT /api/livros/{id}` — atualiza todos os campos (JWT obrigatório).
- `PATCH /api/livros/{id}` — atualiza parcialmente (JWT obrigatório).
- `DELETE /api/livros/{id}` — exclui um livro (JWT obrigatório).
- `POST /api/auth/registrar` — registra usuário com senha armazenada em hash PBKDF2.
- `POST /api/auth/login` — autentica e emite token JWT.
- `GET /api/health` — verifica se a API está online.
- Swagger/OpenAPI em `/swagger`.

## Tecnologias

- .NET 10 / ASP.NET Core Web API
- SQL Server Express
- Microsoft.Data.SqlClient
- JWT Bearer Authentication
- Swagger / OpenAPI

## Banco de dados

O script `database/Chapter_db.sql` reproduz a estrutura do arquivo SQL fornecido na atividade: banco `Chapter` e tabelas `Livros` e `Usuarios`.

Se você já criou o banco `Chapter` no SSMS, **não execute o script novamente**, pois ele usa `CREATE DATABASE` e `CREATE TABLE` sem verificar a existência prévia.

> Observação sobre o enunciado: embora uma parte do texto mencione MySQL, o arquivo `db.sql` disponibilizado e a configuração de ferramentas descrita na própria atividade usam sintaxe T-SQL e SQL Server. Este projeto segue o script e o ambiente SQL Server usados na execução prática.

## Requisitos para executar

- Windows
- .NET 10 SDK
- SQL Server Express com o banco `Chapter` criado
- A conta Windows que executa a API deve ter acesso ao banco

## Configuração local e segurança

O repositório **não contém chave JWT nem conexão vinculada ao computador do autor**. A configuração é fornecida em tempo de execução por variáveis de ambiente.

### Forma simples (recomendada no Windows)

1. Extraia/clone o repositório.
2. Confira se a instância SQL Server local é `localhost\\SQLEXPRESS`. Se o nome for diferente, edite a variável `ConnectionStrings__DefaultConnection` em `Iniciar.bat`.
3. Dê duplo clique em `Iniciar.bat`.
4. O script restaura os pacotes, gera uma chave JWT aleatória temporária e inicia a API.
5. Abra `http://localhost:5080/swagger`.

A chave aleatória é criada para aquela execução e não é salva no GitHub. Ao reiniciar a API, faça login novamente para obter um novo token.

### Configuração manual (PowerShell)

Na pasta que contém `ChapterApi.csproj`, execute:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=localhost\SQLEXPRESS;Database=Chapter;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True'
$env:Jwt__Issuer = 'ChapterApi'
$env:Jwt__Audience = 'ChapterApiClient'
$env:Jwt__ExpirationMinutes = '60'
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
$bytes = New-Object byte[] 48
$rng.GetBytes($bytes)
$rng.Dispose()
$env:Jwt__Key = [Convert]::ToBase64String($bytes)

dotnet restore
dotnet run --launch-profile ChapterApi
```

O arquivo `appsettings.example.json` serve apenas como referência de nomes e formatos. Não o utilize com a chave de exemplo em produção.

## Login de demonstração do banco da atividade

O script original do SENAI insere um usuário de demonstração (`email@sp.br`) com senha inicial `1234`. O serviço de autenticação reconhece essa senha legada somente para a primeira autenticação bem-sucedida e então grava um hash PBKDF2 no campo `Senha`. Novos cadastros já são armazenados com hash.

A senha de demonstração não deve ser reutilizada em sistemas reais nem exposta em uma implantação pública.

## Testes no Swagger

### 1. Login

`POST /api/auth/login`

```json
{
  "email": "email@sp.br",
  "senha": "1234"
}
```

Copie o valor `token` da resposta. No botão **Authorize** do Swagger, cole somente o token, sem aspas e sem digitar `Bearer`; o Swagger adiciona o prefixo.

### 2. Listar livros

`GET /api/livros`

### 3. Cadastrar livro

`POST /api/livros`

```json
{
  "titulo": "O Hobbit",
  "quantidadePaginas": 310,
  "disponivel": true
}
```

### 4. Atualizar livro

`PUT /api/livros/1`

```json
{
  "titulo": "O Hobbit - Edição revisada",
  "quantidadePaginas": 320,
  "disponivel": true
}
```

### 5. Atualizar parcialmente

`PATCH /api/livros/1`

```json
{
  "disponivel": false
}
```

### 6. Excluir livro

`DELETE /api/livros/1`

As operações POST, PUT, PATCH e DELETE exigem autenticação JWT.

## Organização em camadas

- `Controllers/` — endpoints HTTP.
- `Services/` — regras de negócio e autenticação.
- `Repositories/` — acesso a dados.
- `Data/` — criação de conexões SQL Server.
- `Models/` e `DTOs/` — modelos e contratos JSON.
- `Middleware/` — tratamento global de exceções.
- `Swagger/` — configuração de documentação e autorização.

## Status HTTP utilizados

- `200 OK` — consultas e login realizados.
- `201 Created` — livro ou usuário criado.
- `204 No Content` — atualização ou exclusão concluída.
- `400 Bad Request` — dados inválidos.
- `401 Unauthorized` — ausência ou invalidade de autenticação.
- `404 Not Found` — registro não encontrado.
- `409 Conflict` — e-mail já cadastrado.
- `500 Internal Server Error` — falha inesperada.

## Segurança

- Consultas GET são públicas; operações de escrita exigem JWT.
- Senhas novas são armazenadas com PBKDF2.
- Consultas SQL usam parâmetros.
- O campo de senha nunca é retornado pela API.
- Chaves JWT e configurações locais não devem ser commitadas.
- Antes de uma implantação real, use segredos gerenciados e substitua a credencial de demonstração.

## Evidência de testes manuais

Os testes manuais de GET, POST, PUT, PATCH, DELETE, login e consulta após exclusão foram realizados no Swagger durante a execução local. Os códigos observados estão registrados em [`docs/TESTES_MANUAIS.md`](docs/TESTES_MANUAIS.md). Não há alegação de que exista uma suíte automatizada de testes unitários neste repositório.
