# SecondBrain RAG

SecondBrain RAG es una aplicacion Blazor/.NET para construir un segundo cerebro personal con IA local, embeddings y RAG (Retrieval-Augmented Generation), priorizando privacidad y mantenibilidad.

## Inicio rapido (onboarding)

- Levanta PostgreSQL + pgvector con Docker.
- Descarga modelos de Ollama.
- Ejecuta la app Blazor desde `src/SecondBrainApp`.

```powershell
Set-Location "D:\Proyectos\oscar\SecondBrain"
docker compose up -d
ollama pull mxbai-embed-large
ollama pull gemma4:latest
Set-Location ".\src"
dotnet restore .\SecondBrain.sln
dotnet run --project .\SecondBrainApp\SecondBrainApp.csproj
```

## Que hace el proyecto

- Centraliza notas, documentos y contenido wiki.
- Convierte contenido en chunks y embeddings.
- Realiza busqueda semantica Top-K para construir contexto.
- Responde con asistencia local usando contexto recuperado.

Flujo RAG (alto nivel):

```text
Entrada del usuario
    -> Normalizacion de texto
    -> Generacion de embedding
    -> Busqueda vectorial Top-K
    -> Construccion de contexto
    -> Prompt final
    -> Respuesta del LLM
    -> Referencias a fuentes usadas
```

## Stack actual

- .NET 10 / C#
- Blazor Server (`src/SecondBrainApp`)
- Ollama (chat, embeddings y vision)
- PostgreSQL + pgvector (Docker Compose)
- Markdig (`src/SecondBrain.Application`)

## Estructura real

```text
src/
├── Docs/
├── SecondBrainApp/
├── SecondBrain.Application/
├── SecondBrain.Common/
└── SecondBrain.sln

tests/
└── SecondBrain.Application.Tests/
```

## Configuracion

La app registra opciones desde `src/SecondBrainApp/Program.cs` usando `OllamaOptions` y `RagOptions`.

Ejemplo de `src/SecondBrainApp/appsettings.json`:

```json
{
  "DefaultConnection": "Host=localhost;Port=54320;Database=secondbrain;Username=postgres;Password=postgres",
  "OLLAMA": {
    "BaseUrl": "http://localhost:11434",
    "EmbedModel": "mxbai-embed-large",
    "ChatModel": "gemma4:latest",
    "VisionModel": "gemma4:latest",
    "Temperature": 0.2
  },
  "Rag": {
    "ChunkSize": 800,
    "ChunkOverlarp": 120,
    "TopK": 5
  }
}
```

> Nota: `ChunkOverlarp` mantiene el nombre actual del contrato.

## Comandos utiles

Build:

```powershell
Set-Location "D:\Proyectos\oscar\SecondBrain\src"
dotnet build .\SecondBrain.sln
```

Tests:

```powershell
Set-Location "D:\Proyectos\oscar\SecondBrain\src"
dotnet test .\SecondBrain.sln
```

## Troubleshooting rapido

- Si `dotnet build` falla con `MSB3021/MSB3027` por DLL en uso, cierra procesos que tengan bloqueado `SecondBrain.Application.dll` (por ejemplo otra sesion de PowerShell o `dotnet watch`) y vuelve a compilar.
- Si la app no conecta a base de datos, revisa `DefaultConnection` y que Docker exponga `54320` como en `docker-compose.yml`.
- Si falla la parte de IA, verifica que Ollama este levantado y que los modelos configurados en `OLLAMA` existan localmente.

## Documentacion relacionada

- `AGENTS.md`
- `src/AGENTS.md`
- `src/Docs/Database.md`
- `src/Docs/GuardarDoc.md`

## Estado

Proyecto en evolucion incremental como TFM, con foco en correctitud, simplicidad y privacidad.

## Licencia

MIT
