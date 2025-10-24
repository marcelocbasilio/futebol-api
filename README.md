# FutebolAPI

> Program.cs
```c#
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/users", () =>
{
    List<string> names = new List<string> { "João", "Maria", "Yuri Alberto" };
    return names;
});

app.MapPost("/users", (string name) =>
{
    return Results.Ok($"Usuário {name} adicionado com sucesso!");
});

// PUT - Atualiza um usuário (substitui tudo)
app.MapPut("/users/{id}", (int id, string newName) =>
{
    return Results.Ok($"Usuário {id} atualizado para {newName}.");
});

// PATCH - Atualizar parcialmente um usuário (exemplo simples)
app.MapPatch("/users/{id}", (int id, string field, string value) =>
{
    return Results.Ok($"Usuário {id} teve o campo {field} teve o campo atualizado para {value}.");
});

app.MapDelete("/users/{id}", (int id) =>
{
    return Results.Ok($"Usuário {id} removido com sucesso!");
});

app.Run();
```
## Status Code

```
200 (Ok) --------------------> deu certo.
201 (Created) ---------------> recurso criado.
400 (Bad Request) -----------> erro do cliente (enviou dados errados).
404 (Not Found) -------------> recurso não encontrado. 
500 (Internal Server Error) -> problema no servidor.
```
## Add Package

```shell
dotnet add package Microsoft.EntityFrameworkCore --version 7.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 7.0.0
dotnet add package Microsoft.EntityFrameworkCore.sqlite --version 7.0.0

dotnet tool install --global dotnet-ef --version 7.0.0
export PATH=$PATH:$HOME/.dotnet/tools

dotnet ef migrations add InitialCreate
dotnet ef database update
```


```sql
INSERT INTO Times (Name, City, BrazilianTitles, WorldTitles) VALUES 
('Flamengo', 'Rio de Janeiro', 8, 1),
('Palmeiras', 'São Paulo', 12, 0),
('Corinthias', 'São Paulo', 7, 2),
('São Paulo', 'São Paulo', 6, 3),
('Grêmio', 'Porto Alegre', 2, 1),
('Internacional', 'Porto Alegre', 3, 0),
('Atlético Mineiro', 'Belo Horizonte', 2, 1),
('Cruzeiro', 'Belo Horizonte', 4, 0),
('Vasco da Gama', 'Rio de Janeiro', 4, 1),
('Santos', 'Santos', 8, 2);
```
