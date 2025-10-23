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
