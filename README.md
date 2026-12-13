# Notes App

Projeto de aprendizado: uma API em C#/.NET para criar e gerenciar notas com título e descrição. O front-end será feito em Angular em uma etapa posterior.

## Requisitos

- .NET SDK 11

## Executar a API

No terminal, dentro da pasta do projeto:

```powershell
dotnet run
```

Se o comando `dotnet` não for encontrado no Windows, feche e abra o terminal depois da instalação do SDK. Como alternativa, execute usando o caminho completo do `dotnet.exe`.

## Rotas disponíveis

| Método | Rota | Ação |
| --- | --- | --- |
| GET | `/api/notes` | Lista todas as notas |
| GET | `/api/notes/{id}` | Busca uma nota pelo identificador |
| POST | `/api/notes` | Cria uma nota |
| PUT | `/api/notes/{id}` | Atualiza título e descrição |
| DELETE | `/api/notes/{id}` | Exclui uma nota |

Exemplo de corpo para criar ou atualizar uma nota:

```json
{
  "title": "Minha primeira nota",
  "description": "Estou aprendendo como uma API funciona."
}
```

As notas são salvas no arquivo local `notes.db`, criado automaticamente na primeira execução. Esse arquivo é ignorado pelo Git para que o banco local não seja enviado ao repositório.

Durante o desenvolvimento, a API aceita chamadas do Angular em `http://localhost:4200`. Essa origem fica configurada em `Cors:AllowedOrigins` no `appsettings.json`. Se o Angular usar outra porta ou endereço, atualize essa lista.
